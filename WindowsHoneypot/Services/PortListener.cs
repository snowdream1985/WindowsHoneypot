using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public sealed class PortListener : IDisposable
    {
        private readonly object _sync = new object();
        private readonly PortConfiguration _configuration;
        private readonly PortAvailabilityService _availability;
        private readonly Func<ConnectionInfo, Task> _connectionHandler;
        private readonly AuditLogger _logger;
        private readonly Action<PortRuntimeInfo> _statusChanged;
        private PortRuntimeInfo _runtime;
        private TcpListener _listener;
        private CancellationTokenSource _cancellation;
        private Task _acceptTask;

        public PortListener(PortConfiguration configuration, PortAvailabilityService availability,
            Func<ConnectionInfo, Task> connectionHandler, AuditLogger logger, Action<PortRuntimeInfo> statusChanged)
        {
            _configuration = configuration.Copy();
            _availability = availability;
            _connectionHandler = connectionHandler;
            _logger = logger;
            _statusChanged = statusChanged;
            _runtime = new PortRuntimeInfo
            {
                PortId = configuration.Id,
                Port = configuration.Port,
                State = PortRuntimeState.NotStarted,
                Message = "未启动"
            };
        }

        public PortRuntimeInfo Start()
        {
            lock (_sync)
            {
                if (_listener != null)
                {
                    return Snapshot();
                }
            }

            var probe = _availability.Probe(_configuration.Port);
            if (!probe.Available)
            {
                UpdateState(PortRuntimeState.Occupied, probe.Message);
                return Snapshot();
            }

            try
            {
                var listener = TcpListener.Create(_configuration.Port);
                listener.Start();
                lock (_sync)
                {
                    _listener = listener;
                    _cancellation = new CancellationTokenSource();
                }

                UpdateState(PortRuntimeState.Listening, "正在监听 TCP " + _configuration.Port);
                _acceptTask = Task.Run(AcceptLoopAsync);
            }
            catch (SocketException exception)
            {
                var occupied = exception.SocketErrorCode == SocketError.AddressAlreadyInUse;
                UpdateState(occupied ? PortRuntimeState.Occupied : PortRuntimeState.Error,
                    occupied ? "端口 " + _configuration.Port + " 已被占用，未启动监听。" : "监听失败：" + exception.Message);
            }
            catch (Exception exception) when (exception is InvalidOperationException || exception is PlatformNotSupportedException)
            {
                UpdateState(PortRuntimeState.Error, "监听失败：" + exception.Message);
            }

            return Snapshot();
        }

        public PortRuntimeInfo Snapshot()
        {
            lock (_sync)
            {
                return _runtime.Copy();
            }
        }

        public void Stop()
        {
            Task acceptTask;
            lock (_sync)
            {
                if (_listener == null)
                {
                    if (_runtime.State != PortRuntimeState.Occupied && _runtime.State != PortRuntimeState.Error)
                    {
                        UpdateState(PortRuntimeState.Stopped, "已停止");
                    }

                    return;
                }

                _cancellation.Cancel();
                _listener.Stop();
                acceptTask = _acceptTask;
            }

            if (acceptTask != null)
            {
                try
                {
                    acceptTask.Wait(500);
                }
                catch (AggregateException)
                {
                }
            }

            lock (_sync)
            {
                _listener = null;
                _acceptTask = null;
                _cancellation.Dispose();
                _cancellation = null;
            }

            UpdateState(PortRuntimeState.Stopped, "已停止");
        }

        public void Dispose()
        {
            Stop();
        }

        private async Task AcceptLoopAsync()
        {
            var token = _cancellation.Token;
            while (!token.IsCancellationRequested)
            {
                TcpClient client = null;
                try
                {
                    client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                    var remoteEndpoint = client.Client.RemoteEndPoint as IPEndPoint;
                    if (remoteEndpoint == null)
                    {
                        continue;
                    }

                    var connection = new ConnectionInfo
                    {
                        PortId = _configuration.Id,
                        Port = _configuration.Port,
                        SourceAddress = IPNetwork.Normalize(remoteEndpoint.Address),
                        SourcePort = remoteEndpoint.Port,
                        TimestampUtc = DateTime.UtcNow
                    };
                    RegisterConnection();
                    var handling = _connectionHandler(connection);
                    if (handling != null)
                    {
                        ObserveFaults(handling);
                    }
                }
                catch (ObjectDisposedException) when (token.IsCancellationRequested)
                {
                    break;
                }
                catch (SocketException) when (token.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    if (!token.IsCancellationRequested)
                    {
                        _logger.Write("系统", "监听异常", "端口 " + _configuration.Port + "：" + exception.Message, port: _configuration.Port);
                        UpdateState(PortRuntimeState.Error, "监听异常：" + exception.Message);
                    }

                    break;
                }
                finally
                {
                    client?.Close();
                }
            }
        }

        private static void ObserveFaults(Task task)
        {
            task.ContinueWith(completed => { var ignored = completed.Exception; },
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
        }

        private void RegisterConnection()
        {
            lock (_sync)
            {
                _runtime.ConnectionCount++;
                _runtime.LastConnectionUtc = DateTime.UtcNow;
            }

            PublishStatus();
        }

        private void UpdateState(PortRuntimeState state, string message)
        {
            lock (_sync)
            {
                _runtime.State = state;
                _runtime.Message = message;
            }

            PublishStatus();
        }

        private void PublishStatus()
        {
            try
            {
                _statusChanged(Snapshot());
            }
            catch
            {
            }
        }
    }
}
