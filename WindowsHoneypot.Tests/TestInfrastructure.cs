using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using WindowsHoneypot.Models;
using WindowsHoneypot.Services;

namespace WindowsHoneypot.Tests
{
    internal sealed class TestDirectory : IDisposable
    {
        public TestDirectory()
        {
            Path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, true);
            }
        }
    }

    internal sealed class AllowAllProtection : IAddressProtection
    {
        public string GetProtectionReason(IPAddress address, System.Collections.Generic.IEnumerable<string> configuredNetworks)
        {
            return null;
        }
    }

    internal sealed class FakeFirewallService : IFirewallService
    {
        private int _blockCalls;
        private int _unblockCalls;

        public ConcurrentDictionary<string, IPAddress> BlockedAddresses { get; } = new ConcurrentDictionary<string, IPAddress>();
        public TaskCompletionSource<IPAddress> FirstBlock { get; } = new TaskCompletionSource<IPAddress>(TaskCreationOptions.RunContinuationsAsynchronously);
        public int BlockCalls { get { return _blockCalls; } }
        public int UnblockCalls { get { return _unblockCalls; } }

        public Task<FirewallOperationResult> BlockAsync(IPAddress address, bool simulate)
        {
            Interlocked.Increment(ref _blockCalls);
            BlockedAddresses.TryAdd(address.ToString(), address);
            FirstBlock.TrySetResult(address);
            return Task.FromResult(FirewallOperationResult.Succeeded("模拟成功"));
        }

        public Task<FirewallOperationResult> UnblockAsync(IPAddress address, bool simulate)
        {
            Interlocked.Increment(ref _unblockCalls);
            BlockedAddresses.TryRemove(address.ToString(), out _);
            return Task.FromResult(FirewallOperationResult.Succeeded("模拟删除成功"));
        }
    }
}
