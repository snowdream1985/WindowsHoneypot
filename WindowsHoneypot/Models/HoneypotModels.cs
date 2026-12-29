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
                    new PortConfiguration { Id = "ftp", Name = "FTP", Port = 21, Enabled = true, Description = "FTP 连接诱捕" },
                    new PortConfiguration { Id = "ssh", Name = "SSH", Port = 22, Enabled = true, Description = "SSH 连接诱捕" },
                    new PortConfiguration { Id = "telnet", Name = "Telnet", Port = 23, Enabled = true, Description = "Telnet 连接诱捕" },
                    new PortConfiguration { Id = "smtp", Name = "SMTP", Port = 25, Enabled = true, Description = "SMTP 邮件投递连接诱捕" },
                    new PortConfiguration { Id = "dns-tcp", Name = "DNS (TCP)", Port = 53, Enabled = true, Description = "DNS TCP 连接诱捕" },
                    new PortConfiguration { Id = "http-80", Name = "HTTP (80)", Port = 80, Enabled = true, Description = "HTTP 默认端口诱捕" },
                    new PortConfiguration { Id = "pop3", Name = "POP3", Port = 110, Enabled = true, Description = "POP3 邮件接收连接诱捕" },
                    new PortConfiguration { Id = "msrpc", Name = "MS RPC", Port = 135, Enabled = true, Description = "Windows RPC 端点映射连接诱捕" },
                    new PortConfiguration { Id = "netbios", Name = "NetBIOS", Port = 139, Enabled = true, Description = "NetBIOS 会话服务连接诱捕" },
                    new PortConfiguration { Id = "imap", Name = "IMAP", Port = 143, Enabled = true, Description = "IMAP 邮件访问连接诱捕" },
                    new PortConfiguration { Id = "ldap", Name = "LDAP", Port = 389, Enabled = true, Description = "LDAP 目录服务连接诱捕" },
                    new PortConfiguration { Id = "https", Name = "HTTPS", Port = 443, Enabled = true, Description = "HTTPS 加密 Web 连接诱捕" },
                    new PortConfiguration { Id = "smb", Name = "SMB", Port = 445, Enabled = true, Description = "SMB 文件共享连接诱捕" },
                    new PortConfiguration { Id = "smtps", Name = "SMTPS", Port = 465, Enabled = true, Description = "SMTPS 加密邮件投递连接诱捕" },
                    new PortConfiguration { Id = "ldaps", Name = "LDAPS", Port = 636, Enabled = true, Description = "LDAPS 加密目录服务连接诱捕" },
                    new PortConfiguration { Id = "imaps", Name = "IMAPS", Port = 993, Enabled = true, Description = "IMAPS 加密邮件访问连接诱捕" },
                    new PortConfiguration { Id = "pop3s", Name = "POP3S", Port = 995, Enabled = true, Description = "POP3S 加密邮件接收连接诱捕" },
                    new PortConfiguration { Id = "mssql", Name = "MSSQL", Port = 1433, Enabled = true, Description = "Microsoft SQL Server 连接诱捕" },
                    new PortConfiguration { Id = "oracle", Name = "Oracle", Port = 1521, Enabled = true, Description = "Oracle 数据库监听连接诱捕" },
                    new PortConfiguration { Id = "nfs", Name = "NFS", Port = 2049, Enabled = true, Description = "NFS 文件系统连接诱捕" },
                    new PortConfiguration { Id = "zookeeper", Name = "ZooKeeper", Port = 2181, Enabled = true, Description = "ZooKeeper 协调服务连接诱捕" },
                    new PortConfiguration { Id = "docker", Name = "Docker API", Port = 2375, Enabled = true, Description = "Docker 未加密管理 API 连接诱捕" },
                    new PortConfiguration { Id = "mysql", Name = "MySQL", Port = 3306, Enabled = true, Description = "MySQL 连接诱捕" },
                    new PortConfiguration { Id = "rdp", Name = "RDP", Port = 3389, Enabled = true, Description = "Remote Desktop 连接诱捕" },
                    new PortConfiguration { Id = "postgresql", Name = "PostgreSQL", Port = 5432, Enabled = true, Description = "PostgreSQL 连接诱捕" },
                    new PortConfiguration { Id = "amqp", Name = "AMQP", Port = 5672, Enabled = true, Description = "AMQP 消息队列连接诱捕" },
                    new PortConfiguration { Id = "vnc", Name = "VNC", Port = 5900, Enabled = true, Description = "VNC 远程桌面连接诱捕" },
                    new PortConfiguration { Id = "redis", Name = "Redis", Port = 6379, Enabled = true, Description = "Redis 缓存服务连接诱捕" },
                    new PortConfiguration { Id = "kubernetes", Name = "Kubernetes API", Port = 6443, Enabled = true, Description = "Kubernetes API Server 连接诱捕" },
                    new PortConfiguration { Id = "http", Name = "HTTP", Port = 8080, Enabled = true, Description = "HTTP 备用端口（8080）诱捕" },
                    new PortConfiguration { Id = "elasticsearch", Name = "Elasticsearch", Port = 9200, Enabled = true, Description = "Elasticsearch HTTP 接口连接诱捕" },
                    new PortConfiguration { Id = "memcached", Name = "Memcached", Port = 11211, Enabled = true, Description = "Memcached 缓存服务连接诱捕" },
                    new PortConfiguration { Id = "rabbitmq", Name = "RabbitMQ 管理", Port = 15672, Enabled = true, Description = "RabbitMQ 管理界面连接诱捕" },
                    new PortConfiguration { Id = "mongodb", Name = "MongoDB", Port = 27017, Enabled = true, Description = "MongoDB 数据库连接诱捕" }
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
