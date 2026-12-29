using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public interface IFirewallService
    {
        Task<FirewallOperationResult> BlockAsync(IPAddress address, bool simulate);
        Task<FirewallOperationResult> UnblockAsync(IPAddress address, bool simulate);
    }

    public sealed class WindowsFirewallService : IFirewallService
    {
        private static readonly string NetshPath = Path.Combine(Environment.SystemDirectory, "netsh.exe");

        public async Task<FirewallOperationResult> BlockAsync(IPAddress address, bool simulate)
        {
            var normalized = IPNetwork.Normalize(address).ToString();
            if (simulate)
            {
                return FirewallOperationResult.Succeeded("模拟创建入站/出站全局拦截规则。");
            }

            return await Task.Run(() => BlockCore(normalized)).ConfigureAwait(false);
        }

        public async Task<FirewallOperationResult> UnblockAsync(IPAddress address, bool simulate)
        {
            var normalized = IPNetwork.Normalize(address).ToString();
            if (simulate)
            {
                return FirewallOperationResult.Succeeded("模拟删除入站/出站全局拦截规则。");
            }

            return await Task.Run(() => UnblockCore(normalized)).ConfigureAwait(false);
        }

        private static FirewallOperationResult BlockCore(string address)
        {
            var inboundRule = GetRuleName(address, "In");
            var outboundRule = GetRuleName(address, "Out");
            RunNetsh(DeleteArguments(inboundRule));
            RunNetsh(DeleteArguments(outboundRule));

            var inbound = RunNetsh(AddArguments(inboundRule, "in", address));
            if (!inbound.Success)
            {
                return inbound;
            }

            var outbound = RunNetsh(AddArguments(outboundRule, "out", address));
            if (!outbound.Success)
            {
                RunNetsh(DeleteArguments(inboundRule));
                return outbound;
            }

            return FirewallOperationResult.Succeeded("已创建入站/出站规则，适用于所有配置文件和全部本地端口。");
        }

        private static FirewallOperationResult UnblockCore(string address)
        {
            var inbound = RunNetsh(DeleteArguments(GetRuleName(address, "In")));
            var outbound = RunNetsh(DeleteArguments(GetRuleName(address, "Out")));
            if (!inbound.Success || !outbound.Success)
            {
                return FirewallOperationResult.Failed("防火墙规则删除失败：" + inbound.Message + " " + outbound.Message);
            }

            return FirewallOperationResult.Succeeded("入站/出站拦截规则已删除。");
        }

        internal static string AddArguments(string ruleName, string direction, string address)
        {
            IPAddress parsed;
            if (!IPAddress.TryParse(address, out parsed) || (direction != "in" && direction != "out") ||
                ruleName != GetRuleName(IPNetwork.Normalize(parsed).ToString(), direction == "in" ? "In" : "Out"))
            {
                throw new ArgumentException("防火墙规则参数无效。");
            }

            return "advfirewall firewall add rule name=\"" + ruleName + "\" dir=" + direction +
                " action=block remoteip=" + IPNetwork.Normalize(parsed) + " protocol=any enable=yes profile=any";
        }

        private static string DeleteArguments(string ruleName)
        {
            return "advfirewall firewall delete rule name=\"" + ruleName + "\"";
        }

        private static string GetRuleName(string address, string direction)
        {
            return "WindowsHoneypot " + address + " " + direction;
        }

        private static FirewallOperationResult RunNetsh(string arguments)
        {
            try
            {
                using (var process = new Process())
                {
                    process.StartInfo = new ProcessStartInfo
                    {
                        FileName = NetshPath,
                        Arguments = arguments,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };
                    process.Start();
                    var standardOutput = process.StandardOutput.ReadToEnd();
                    var standardError = process.StandardError.ReadToEnd();
                    if (!process.WaitForExit(10000))
                    {
                        process.Kill();
                        return FirewallOperationResult.Failed("netsh 执行超时。");
                    }

                    var output = (standardOutput + " " + standardError).Trim();
                    return process.ExitCode == 0
                        ? FirewallOperationResult.Succeeded(output)
                        : FirewallOperationResult.Failed(string.IsNullOrWhiteSpace(output) ? "netsh 退出代码 " + process.ExitCode : output);
                }
            }
            catch (Exception exception) when (exception is System.ComponentModel.Win32Exception || exception is InvalidOperationException ||
                exception is IOException || exception is PlatformNotSupportedException)
            {
                return FirewallOperationResult.Failed("无法执行 Windows 防火墙命令：" + exception.Message);
            }
        }
    }
}
