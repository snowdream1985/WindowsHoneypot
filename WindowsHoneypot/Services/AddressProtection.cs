using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace WindowsHoneypot.Services
{
    public interface IAddressProtection
    {
        string GetProtectionReason(IPAddress address, IEnumerable<string> configuredNetworks);
    }

    public sealed class AddressProtection : IAddressProtection
    {
        public string GetProtectionReason(IPAddress address, IEnumerable<string> configuredNetworks)
        {
            address = IPNetwork.Normalize(address);
            if (IPAddress.IsLoopback(address) || address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any))
            {
                return "回环或未指定地址受保护";
            }

            if (address.IsIPv6LinkLocal || address.IsIPv6Multicast || IPNetwork.IsContained(address, "169.254.0.0/16") ||
                IPNetwork.IsContained(address, "224.0.0.0/4") || IPNetwork.IsContained(address, "0.0.0.0/8"))
            {
                return "链路本地、组播或保留地址受保护";
            }

            foreach (var localAddress in GetAutomaticAddresses())
            {
                if (localAddress.Equals(address))
                {
                    return "本机、网关或 DNS 地址受保护";
                }
            }

            foreach (var network in configuredNetworks ?? Enumerable.Empty<string>())
            {
                if (IPNetwork.IsContained(address, network))
                {
                    return "命中用户保护范围 " + network;
                }
            }

            return null;
        }

        private static IEnumerable<IPAddress> GetAutomaticAddresses()
        {
            var addresses = new HashSet<IPAddress>();
            try
            {
                foreach (var networkInterface in NetworkInterface.GetAllNetworkInterfaces())
                {
                    var properties = networkInterface.GetIPProperties();
                    foreach (var address in properties.UnicastAddresses.Select(item => item.Address))
                    {
                        addresses.Add(IPNetwork.Normalize(address));
                    }

                    foreach (var address in properties.GatewayAddresses.Select(item => item.Address))
                    {
                        addresses.Add(IPNetwork.Normalize(address));
                    }

                    foreach (var address in properties.DnsAddresses)
                    {
                        addresses.Add(IPNetwork.Normalize(address));
                    }
                }
            }
            catch (NetworkInformationException)
            {
                return addresses;
            }
            catch (PlatformNotSupportedException)
            {
                return addresses;
            }

            return addresses;
        }
    }

    public static class IPNetwork
    {
        public static IPAddress Normalize(IPAddress address)
        {
            if (address == null)
            {
                throw new ArgumentNullException(nameof(address));
            }

            return address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        }

        public static bool IsValid(string network)
        {
            if (string.IsNullOrWhiteSpace(network))
            {
                return false;
            }

            try
            {
                var parts = network.Trim().Split('/');
                if (parts.Length > 2)
                {
                    return false;
                }

                IPAddress address;
                if (!IPAddress.TryParse(parts[0], out address))
                {
                    return false;
                }

                if (parts.Length == 1)
                {
                    return true;
                }

                int prefix;
                var maximum = Normalize(address).AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
                return int.TryParse(parts[1], out prefix) && prefix >= 0 && prefix <= maximum;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public static bool IsContained(IPAddress candidate, string network)
        {
            if (!IsValid(network))
            {
                return false;
            }

            candidate = Normalize(candidate);
            var parts = network.Trim().Split('/');
            var networkAddress = Normalize(IPAddress.Parse(parts[0]));
            if (candidate.AddressFamily != networkAddress.AddressFamily)
            {
                return false;
            }

            var prefix = parts.Length == 1
                ? (candidate.AddressFamily == AddressFamily.InterNetwork ? 32 : 128)
                : int.Parse(parts[1]);
            var candidateBytes = candidate.GetAddressBytes();
            var networkBytes = networkAddress.GetAddressBytes();
            var wholeBytes = prefix / 8;
            var remainingBits = prefix % 8;

            for (var index = 0; index < wholeBytes; index++)
            {
                if (candidateBytes[index] != networkBytes[index])
                {
                    return false;
                }
            }

            if (remainingBits == 0)
            {
                return true;
            }

            var mask = (byte)(0xff << (8 - remainingBits));
            return (candidateBytes[wholeBytes] & mask) == (networkBytes[wholeBytes] & mask);
        }
    }
}
