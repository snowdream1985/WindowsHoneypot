using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace WindowsHoneypot.Models
{
    public sealed class HoneypotConfiguration
    {
        public int SchemaVersion { get; set; } = 1;
        public bool AutoStart { get; set; }
        public bool AutoBlock { get; set; } = true;
        public bool SimulateFirewall { get; set; }
        public List<string> ProtectedAddresses { get; set; } = new List<string>();
        public List<PortConfiguration> Ports { get; set; } = new List<PortConfiguration>();

        public static HoneypotConfiguration CreateDefault()
        {
            return new HoneypotConfiguration
            {
                ProtectedAddresses = new List<string> { "127.0.0.0/8", "::1/128" },
                Ports = new List<PortConfiguration>
                {
                    new PortConfiguration { Id = "ssh", Name = "SSH", Port = 22, Enabled = true, Description = "SSH 连接诱捕" },
                    new PortConfiguration { Id = "ftp", Name = "FTP", Port = 21, Enabled = true, Description = "FTP 连接诱捕" },
                    new PortConfiguration { Id = "mysql", Name = "MySQL", Port = 3306, Enabled = true, Description = "MySQL 连接诱捕" },
                    new PortConfiguration { Id = "http", Name = "HTTP", Port = 8080, Enabled = true, Description = "HTTP 连接诱捕" }
                }
            };
        }

        public HoneypotConfiguration Copy()
        {
            return new HoneypotConfiguration
            {
                SchemaVersion = SchemaVersion,
                AutoStart = AutoStart,
                AutoBlock = AutoBlock,
                SimulateFirewall = SimulateFirewall,
                ProtectedAddresses = ProtectedAddresses == null ? new List<string>() : new List<string>(ProtectedAddresses),
                Ports = Ports == null ? new List<PortConfiguration>() : Ports.Select(port => port.Copy()).ToList()
            };
        }
    }

    public sealed class PortConfiguration
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Name { get; set; } = "自定义 TCP";
        public int Port { get; set; }
        public bool Enabled { get; set; }
        public string Description { get; set; } = string.Empty;

        public PortConfiguration Copy()
        {
            return (PortConfiguration)MemberwiseClone();
        }
    }

    public enum PortRuntimeState
    {
        NotStarted,
        Listening,
        Stopped,
        Occupied,
        Error
    }

    public sealed class PortRuntimeInfo
    {
        public string PortId { get; set; }
        public int Port { get; set; }
        public PortRuntimeState State { get; set; }
        public string Message { get; set; } = string.Empty;
        public long ConnectionCount { get; set; }
        public DateTime? LastConnectionUtc { get; set; }

        public PortRuntimeInfo Copy()
        {
            return (PortRuntimeInfo)MemberwiseClone();
        }
    }

    public sealed class ConnectionInfo
    {
        public string PortId { get; set; }
        public int Port { get; set; }
        public IPAddress SourceAddress { get; set; }
        public int SourcePort { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    }

    public sealed class LogEntry
    {
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
        public string Category { get; set; } = "系统";
        public string Action { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string SourceAddress { get; set; } = string.Empty;
        public int? Port { get; set; }
    }

    public sealed class BlockedAddress
    {
        public string Address { get; set; } = string.Empty;
        public DateTime FirstSeenUtc { get; set; } = DateTime.UtcNow;
        public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
        public int LastPort { get; set; }
        public bool Simulated { get; set; }

        public BlockedAddress Copy()
        {
            return (BlockedAddress)MemberwiseClone();
        }
    }

    public sealed class FirewallOperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static FirewallOperationResult Succeeded(string message)
        {
            return new FirewallOperationResult { Success = true, Message = message };
        }

        public static FirewallOperationResult Failed(string message)
        {
            return new FirewallOperationResult { Success = false, Message = message };
        }
    }
}
