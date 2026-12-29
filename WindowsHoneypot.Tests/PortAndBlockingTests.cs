using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using WindowsHoneypot.Models;
using WindowsHoneypot.Services;
using Xunit;

namespace WindowsHoneypot.Tests
{
    public sealed class PortAndBlockingTests
    {
        [Fact]
        public void OccupiedPortIsReportedBeforeListenerStarts()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            try
            {
                var port = ((IPEndPoint)listener.LocalEndpoint).Port;
                var result = new PortAvailabilityService().Probe(port);

                Assert.False(result.Available);
                Assert.Contains(port.ToString(), result.Message);
            }
            finally
            {
                listener.Stop();
            }
        }

        [Fact]
        public async Task RepeatedConnectionsCreateOnlyOneRuleAndCanBeUnblocked()
        {
            using (var directory = new TestDirectory())
            {
                var logger = new AuditLogger(Path.Combine(directory.Path, "Logs"));
                var firewall = new FakeFirewallService();
                var blocker = new IPBlocker(Path.Combine(directory.Path, "blocked.json"), logger, firewall, new AllowAllProtection());
                var configuration = HoneypotConfiguration.CreateDefault();
                configuration.SimulateFirewall = true;
                configuration.ProtectedAddresses.Clear();
                blocker.UpdateConfiguration(configuration);
                var address = IPAddress.Parse("203.0.113.10");

                await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => blocker.BlockAsync(address, 8080)));

                Assert.Equal(1, firewall.BlockCalls);
                Assert.Single(blocker.Snapshot());
                Assert.True(await blocker.UnblockAsync(address.ToString()));
                Assert.Equal(1, firewall.UnblockCalls);
                Assert.Empty(blocker.Snapshot());
            }
        }

        [Fact]
        public async Task LoopbackConnectionIsCapturedWithoutRealFirewallCommands()
        {
            using (var directory = new TestDirectory())
            {
                var firewall = new FakeFirewallService();
                using (var engine = new HoneypotEngine(directory.Path, firewall, new AllowAllProtection()))
                {
                    var configuration = HoneypotConfiguration.CreateDefault();
                    configuration.SimulateFirewall = true;
                    configuration.ProtectedAddresses.Clear();
                    configuration.Ports.Clear();
                    configuration.Ports.Add(new PortConfiguration
                    {
                        Id = "test-http",
                        Name = "Test HTTP",
                        Port = GetFreePort(),
                        Enabled = true,
                        Description = "Integration test"
                    });

                    engine.ApplyConfiguration(configuration, true);
                    Assert.Equal(PortRuntimeState.Listening, engine.GetPortStatuses().Single().State);
                    using (var client = new TcpClient())
                    {
                        await client.ConnectAsync(IPAddress.Loopback, configuration.Ports[0].Port);
                    }

                    var blocked = await Task.WhenAny(firewall.FirstBlock.Task, Task.Delay(TimeSpan.FromSeconds(5)));
                    Assert.Same(firewall.FirstBlock.Task, blocked);
                    Assert.Equal(IPAddress.Loopback, await firewall.FirstBlock.Task);
                    Assert.Equal(1, engine.GetPortStatuses().Single().ConnectionCount);
                    Assert.Contains(engine.GetRecentLogs(100), entry => entry.Category == "访问" && entry.SourceAddress == "127.0.0.1");
                    Assert.Contains(engine.GetRecentLogs(100), entry => entry.Category == "封禁" && entry.Action == "模拟拦截");
                }
            }
        }

        [Fact]
        public void EngineReportsOccupiedPortClearly()
        {
            var occupiedListener = TcpListener.Create(0);
            occupiedListener.Start();
            try
            {
                using (var directory = new TestDirectory())
                using (var engine = new HoneypotEngine(directory.Path, new FakeFirewallService(), new AllowAllProtection()))
                {
                    var configuration = HoneypotConfiguration.CreateDefault();
                    configuration.SimulateFirewall = true;
                    configuration.Ports.Clear();
                    configuration.Ports.Add(new PortConfiguration
                    {
                        Id = "occupied",
                        Name = "Occupied",
                        Port = ((IPEndPoint)occupiedListener.LocalEndpoint).Port,
                        Enabled = true
                    });

                    engine.ApplyConfiguration(configuration, true);

                    Assert.Equal(PortRuntimeState.Occupied, engine.GetPortStatuses().Single().State);
                    Assert.Contains("占用", engine.GetPortStatuses().Single().Message);
                }
            }
            finally
            {
                occupiedListener.Stop();
            }
        }

        private static int GetFreePort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }
    }
}
