using System.Linq;
using System.Net.NetworkInformation;

namespace WindowsHoneypot.Services
{
    public sealed class PortProbeResult
    {
        public bool Available { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public sealed class PortAvailabilityService
    {
        public PortProbeResult Probe(int port)
        {
            if (port < 1 || port > 65535)
            {
                return new PortProbeResult { Available = false, Message = "端口必须在 1-65535 之间。" };
            }

            var listeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners()
                .Where(endpoint => endpoint.Port == port).ToList();
            if (listeners.Count == 0)
            {
                return new PortProbeResult { Available = true, Message = "端口 " + port + " 当前未监听；启动时仍会再次检查绑定结果。" };
            }

            var endpoints = string.Join("、", listeners.Take(5).Select(endpoint => endpoint.ToString()).Distinct());
            return new PortProbeResult
            {
                Available = false,
                Message = "端口 " + port + " 已被占用（" + endpoints + "），未启动监听。"
            };
        }
    }
}
