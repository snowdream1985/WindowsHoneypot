using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public sealed class IPBlocker
    {
        private readonly object _sync = new object();
        private readonly string _storePath;
        private readonly AuditLogger _logger;
        private readonly IFirewallService _firewall;
        private readonly IAddressProtection _protection;
        private readonly Dictionary<string, BlockedAddress> _blocked;
        private readonly HashSet<string> _pending = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private HoneypotConfiguration _configuration = HoneypotConfiguration.CreateDefault();
        private DateTime _lastStoreFlushUtc = DateTime.UtcNow;

        public IPBlocker(string storePath, AuditLogger logger, IFirewallService firewall, IAddressProtection protection)
        {
            _storePath = storePath ?? throw new ArgumentNullException(nameof(storePath));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _firewall = firewall ?? throw new ArgumentNullException(nameof(firewall));
            _protection = protection ?? throw new ArgumentNullException(nameof(protection));

            try
            {
                _blocked = (JsonFileStore.Read<List<BlockedAddress>>(_storePath) ?? new List<BlockedAddress>())
                    .Where(item => item != null && IPAddress.TryParse(item.Address, out _))
                    .ToDictionary(item => IPNetwork.Normalize(IPAddress.Parse(item.Address)).ToString(), StringComparer.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is System.IO.IOException || exception is ArgumentException || exception is InvalidOperationException)
            {
                _blocked = new Dictionary<string, BlockedAddress>(StringComparer.OrdinalIgnoreCase);
                _logger.Write("系统", "封禁记录读取失败", exception.Message);
            }
        }

        public event Action BlockedChanged;

        public void UpdateConfiguration(HoneypotConfiguration configuration)
        {
            lock (_sync)
            {
                _configuration = configuration.Copy();
            }
        }

        public IReadOnlyList<BlockedAddress> Snapshot()
        {
            lock (_sync)
            {
                return _blocked.Values.OrderByDescending(item => item.LastSeenUtc).Select(item => item.Copy()).ToList();
            }
        }

        public async Task BlockAsync(IPAddress address, int port)
        {
            var normalized = IPNetwork.Normalize(address).ToString();
            HoneypotConfiguration configuration;
            BlockedAddress existing = null;
            var flushRepeatedVisit = false;

            lock (_sync)
            {
                configuration = _configuration.Copy();
                if (_blocked.TryGetValue(normalized, out existing))
                {
                    existing.LastSeenUtc = DateTime.UtcNow;
                    existing.LastPort = port;
                    flushRepeatedVisit = DateTime.UtcNow - _lastStoreFlushUtc > TimeSpan.FromMinutes(1);
                }
                else if (!_pending.Add(normalized))
                {
                    return;
                }
            }

            if (existing != null)
            {
                if (flushRepeatedVisit)
                {
                    PersistSnapshot();
                }

                return;
            }

            try
            {
                var reason = _protection.GetProtectionReason(address, configuration.ProtectedAddresses);
                if (!string.IsNullOrEmpty(reason))
                {
                    _logger.Write("封禁", "跳过", reason, normalized, port);
                    return;
                }

                if (!configuration.AutoBlock)
                {
                    _logger.Write("封禁", "未执行", "自动封禁已停用。", normalized, port);
                    return;
                }

                var result = await _firewall.BlockAsync(address, configuration.SimulateFirewall).ConfigureAwait(false);
                if (!result.Success)
                {
                    _logger.Write("封禁", "失败", result.Message, normalized, port);
                    return;
                }

                lock (_sync)
                {
                    _blocked[normalized] = new BlockedAddress
                    {
                        Address = normalized,
                        FirstSeenUtc = DateTime.UtcNow,
                        LastSeenUtc = DateTime.UtcNow,
                        LastPort = port,
                        Simulated = configuration.SimulateFirewall
                    };
                }

                PersistSnapshot();
                _logger.Write("封禁", configuration.SimulateFirewall ? "模拟拦截" : "已拦截",
                    result.Message, normalized, port);
                NotifyBlockedChanged();
            }
            catch (Exception exception)
            {
                _logger.Write("封禁", "失败", "处理来源地址时发生错误：" + exception.Message, normalized, port);
            }
            finally
            {
                lock (_sync)
                {
                    _pending.Remove(normalized);
                }
            }
        }

        public async Task<bool> UnblockAsync(string address)
        {
            IPAddress parsed;
            if (!IPAddress.TryParse(address, out parsed))
            {
                return false;
            }

            var normalized = IPNetwork.Normalize(parsed).ToString();
            BlockedAddress entry;
            lock (_sync)
            {
                if (!_blocked.TryGetValue(normalized, out entry))
                {
                    return true;
                }

                entry = entry.Copy();
            }

            var result = await _firewall.UnblockAsync(parsed, entry.Simulated).ConfigureAwait(false);
            if (!result.Success)
            {
                _logger.Write("封禁", "解除失败", result.Message, normalized, entry.LastPort);
                return false;
            }

            lock (_sync)
            {
                _blocked.Remove(normalized);
            }

            PersistSnapshot();
            _logger.Write("封禁", "已解除", result.Message, normalized, entry.LastPort);
            NotifyBlockedChanged();
            return true;
        }

        public void Flush()
        {
            PersistSnapshot();
        }

        private void PersistSnapshot()
        {
            try
            {
                List<BlockedAddress> snapshot;
                lock (_sync)
                {
                    snapshot = _blocked.Values.Select(item => item.Copy()).ToList();
                    _lastStoreFlushUtc = DateTime.UtcNow;
                }

                JsonFileStore.Write(_storePath, snapshot);
            }
            catch (Exception exception) when (exception is System.IO.IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
            {
                _logger.Write("系统", "封禁记录保存失败", exception.Message);
            }
        }

        private void NotifyBlockedChanged()
        {
            try
            {
                BlockedChanged?.Invoke();
            }
            catch
            {
            }
        }
    }
}
