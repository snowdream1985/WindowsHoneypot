using System.IO;
using System.Linq;
using System.Net;
using WindowsHoneypot.Models;
using WindowsHoneypot.Services;
using Xunit;

namespace WindowsHoneypot.Tests
{
    public sealed class ConfigurationAndProtectionTests
    {
        [Fact]
        public void DefaultsContainRequiredPorts()
        {
            var configuration = HoneypotConfiguration.CreateDefault();

            Assert.Equal(new[] { 21, 22, 3306, 8080 }, configuration.Ports.Select(port => port.Port).OrderBy(port => port));
            Assert.All(configuration.Ports, port => Assert.True(port.Enabled));
            Assert.False(configuration.AutoStart);
        }

        [Fact]
        public void ConfigurationRoundTripsThroughJson()
        {
            using (var directory = new TestDirectory())
            {
                var service = new ConfigurationService(Path.Combine(directory.Path, "honeypot.json"));
                var expected = HoneypotConfiguration.CreateDefault();
                expected.AutoBlock = false;
                expected.SimulateFirewall = true;
                expected.ProtectedAddresses.Add("192.168.50.0/24");
                expected.Ports[0].Port = 2222;

                service.Save(expected);
                var actual = service.Load();

                Assert.Equal(2222, actual.Ports[0].Port);
                Assert.False(actual.AutoBlock);
                Assert.True(actual.SimulateFirewall);
                Assert.Contains("192.168.50.0/24", actual.ProtectedAddresses);
            }
        }

        [Fact]
        public void ValidationRejectsDuplicatePortsAndInvalidNetworks()
        {
            var configuration = HoneypotConfiguration.CreateDefault();
            configuration.Ports[1].Port = configuration.Ports[0].Port;
            Assert.Throws<InvalidDataException>(() => ConfigurationService.Validate(configuration));

            configuration = HoneypotConfiguration.CreateDefault();
            configuration.ProtectedAddresses.Add("not-an-address");
            Assert.Throws<InvalidDataException>(() => ConfigurationService.Validate(configuration));
        }

        [Theory]
        [InlineData("192.168.1.15", "192.168.1.0/24", true)]
        [InlineData("192.168.2.15", "192.168.1.0/24", false)]
        [InlineData("::ffff:192.168.1.15", "192.168.1.0/24", true)]
        [InlineData("2001:db8::15", "2001:db8::/32", true)]
        [InlineData("2001:db9::15", "2001:db8::/32", false)]
        public void CidrMatchingSupportsIPv4IPv6AndMappedAddresses(string address, string network, bool expected)
        {
            Assert.Equal(expected, IPNetwork.IsContained(IPAddress.Parse(address), network));
        }

        [Fact]
        public void BuiltInAndConfiguredProtectionPreventBlocking()
        {
            var protection = new AddressProtection();

            Assert.NotNull(protection.GetProtectionReason(IPAddress.Loopback, new string[0]));
            Assert.NotNull(protection.GetProtectionReason(IPAddress.Parse("192.168.50.8"), new[] { "192.168.50.0/24" }));
            Assert.Null(protection.GetProtectionReason(IPAddress.Parse("203.0.113.8"), new[] { "192.168.50.0/24" }));
        }
    }
}
