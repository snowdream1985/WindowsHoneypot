using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public sealed class HoneypotEngine : IDisposable
    {
        private readonly object _sync = new object();
        private readonly ConfigurationService _configurationService;
        private readonly AuditLogger _logger;
        private readonly PortAvailabilityService _availability = new PortAvailabilityService();
        private readonly IPBlocker _blocker;
        private readonly Dictionary<string, PortListener> _listeners = new Dictionary<string, PortListener>(StringComparer.OrdinalIgnoreCase);
        private bool _disposed;

        public HoneypotEngine(string dataDirectory)
            : this(dataDirectory, new WindowsFirewallService(), new AddressProtection())
        {
        }

        public HoneypotEngine(string dataDirectory, IFirewallService firewall, IAddressProtection protection)
        {
            DataDirectory = dataDirectory ?? throw new ArgumentNullException(nameof(dataDirectory));
            Directory.CreateDirectory(DataDirectory);
            _logger = new AuditLogger(Path.Combine(DataDirectory, "Logs"));
            _configurationService = new ConfigurationService(Path.Combine(DataDirectory, "Config", "honeypot.json"));
            _blocker = new IPBlocker(Path.Combine(DataDirectory, "Config", "blocked.json"), _logger, firewall, protection);
            _logger.EntryWritten += entry => LogReceived?.Invoke(entry);
            _blocker.BlockedChanged += () => BlockedChanged?.Invoke();

            try
            {
                Configuration = _configurationService.Load();
            }
            catch (Exception exception) when (exception is IOException || exception is ArgumentException || exception is InvalidOperationException)
            {
                Configuration = HoneypotConfiguration.CreateDefault();
                _logger.Write("配置", "读取失败", "已临时加载默认配置，原文件未被覆盖：" + exception.Message);
            }

            _blocker.UpdateConfiguration(Configuration);
        }

        public string DataDirectory { get; }
        public string LogDirectory { get { return _logger.LogDirectory; } }
        public HoneypotConfiguration Configuration { get; private set; }
        public event Action<LogEntry> LogReceived;
        public event Action<PortRuntimeInfo> PortStatusChanged;
        public event Action BlockedChanged;

        public void ApplyConfiguration(HoneypotConfiguration configuration, bool startEnabledPorts)
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                _configurationService.Save(configuration);
                StopListenersCore();
                LogConfigurationChanges(Configuration, configuration);
                Configuration = configuration.Copy();
                _blocker.UpdateConfiguration(Configuration);
                _logger.Write("配置", "已保存", "端口、监听与安全设置已保存。");
            }

            if (startEnabledPorts)
            {
                StartEnabledPorts();
            }
        }

        public void StartEnabledPorts()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                foreach (var port in Configuration.Ports.Where(item => item.Enabled))
                {
                    if (_listeners.ContainsKey(port.Id))
                    {
                        continue;
                    }

                    var listener = new PortListener(port, _availability, HandleConnectionAsync, _logger,
                        runtime => PortStatusChanged?.Invoke(runtime));
                    _listeners.Add(port.Id, listener);
                    var status = listener.Start();
                    if (status.State == PortRuntimeState.Listening)
                    {
                        _logger.Write("系统", "监听已启动", status.Message, port: port.Port);
                    }
                    else
                    {
                        _logger.Write("系统", status.State == PortRuntimeState.Occupied ? "端口被占用" : "监听启动失败",
                            status.Message, port: port.Port);
                    }
                }
            }
        }

        public void StopAll()
        {
            ThrowIfDisposed();
            lock (_sync)
            {
                StopListenersCore();
            }
        }

        public IReadOnlyList<PortRuntimeInfo> GetPortStatuses()
        {
            lock (_sync)
            {
                return Configuration.Ports.Select(port =>
                {
                    PortListener listener;
                    return _listeners.TryGetValue(port.Id, out listener)
                        ? listener.Snapshot()
                        : new PortRuntimeInfo { PortId = port.Id, Port = port.Port, State = PortRuntimeState.NotStarted, Message = "未启动" };
                }).ToList();
            }
        }

        public IReadOnlyList<BlockedAddress> GetBlockedAddresses()
        {
            return _blocker.Snapshot();
        }

        public IReadOnlyList<LogEntry> GetRecentLogs(int maximumCount)
        {
            return _logger.ReadRecent(maximumCount);
        }

        public PortProbeResult ProbePort(int port)
        {
            return _availability.Probe(port);
        }

        public Task<bool> UnblockAsync(string address)
        {
            return _blocker.UnblockAsync(address);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            lock (_sync)
            {
                StopListenersCore();
                _blocker.Flush();
                _disposed = true;
            }
        }

        private async Task HandleConnectionAsync(ConnectionInfo connection)
        {
            try
            {
                _logger.Write("访问", "TCP 连接", "捕获到来源连接。", connection.SourceAddress.ToString(), connection.Port);
                await _blocker.BlockAsync(connection.SourceAddress, connection.Port).ConfigureAwait(false);
            }
            catch (Exception exception)
            {
                _logger.Write("系统", "连接处理失败", exception.Message, connection.SourceAddress.ToString(), connection.Port);
            }
        }

        private void StopListenersCore()
        {
            foreach (var listener in _listeners.Values)
            {
                var status = listener.Snapshot();
                listener.Dispose();
                if (status.State == PortRuntimeState.Listening)
                {
                    _logger.Write("系统", "监听已停止", "TCP " + status.Port + " 已停止。", port: status.Port);
                }
            }

            _listeners.Clear();
        }

        private void LogConfigurationChanges(HoneypotConfiguration oldConfiguration, HoneypotConfiguration newConfiguration)
        {
            var oldPorts = oldConfiguration.Ports.ToDictionary(port => port.Id, StringComparer.OrdinalIgnoreCase);
            var newPorts = newConfiguration.Ports.ToDictionary(port => port.Id, StringComparer.OrdinalIgnoreCase);
            foreach (var port in newConfiguration.Ports)
            {
                PortConfiguration oldPort;
                if (!oldPorts.TryGetValue(port.Id, out oldPort))
                {
                    _logger.Write("配置", "新增端口", port.Name + " TCP " + port.Port + "，" + (port.Enabled ? "启用" : "停用"), port: port.Port);
                }
                else if (oldPort.Name != port.Name || oldPort.Port != port.Port || oldPort.Enabled != port.Enabled || oldPort.Description != port.Description)
                {
                    _logger.Write("配置", "修改端口", port.Name + "：TCP " + oldPort.Port + " → " + port.Port +
                        "，" + (port.Enabled ? "启用" : "停用"), port: port.Port);
                }
            }

            foreach (var port in oldConfiguration.Ports.Where(port => !newPorts.ContainsKey(port.Id)))
            {
                _logger.Write("配置", "删除端口", port.Name + " TCP " + port.Port, port: port.Port);
            }

            if (oldConfiguration.AutoBlock != newConfiguration.AutoBlock || oldConfiguration.SimulateFirewall != newConfiguration.SimulateFirewall)
            {
                _logger.Write("配置", "封禁策略变更", "自动封禁：" + (newConfiguration.AutoBlock ? "启用" : "停用") +
                    "；模拟模式：" + (newConfiguration.SimulateFirewall ? "启用" : "停用"));
            }

            if (!oldConfiguration.ProtectedAddresses.SequenceEqual(newConfiguration.ProtectedAddresses))
            {
                _logger.Write("配置", "保护范围变更", "保护地址/CIDR 共 " + newConfiguration.ProtectedAddresses.Count + " 项。");
            }

            if (oldConfiguration.AutoStart != newConfiguration.AutoStart)
            {
                _logger.Write("配置", "启动策略变更", "启动界面时自动监听：" + (newConfiguration.AutoStart ? "启用" : "停用"));
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(HoneypotEngine));
            }
        }
    }
}
