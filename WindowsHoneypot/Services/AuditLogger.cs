using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using WindowsHoneypot.Models;

namespace WindowsHoneypot.Services
{
    public sealed class AuditLogger
    {
        private readonly object _sync = new object();
        private readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();
        private readonly UTF8Encoding _utf8WithoutBom = new UTF8Encoding(false);

        public AuditLogger(string logDirectory)
        {
            LogDirectory = logDirectory ?? throw new ArgumentNullException(nameof(logDirectory));
            Directory.CreateDirectory(LogDirectory);
        }

        public string LogDirectory { get; }
        public event Action<LogEntry> EntryWritten;

        public void Write(string category, string action, string message, string sourceAddress = "", int? port = null)
        {
            Write(new LogEntry
            {
                Category = category,
                Action = action,
                Message = message,
                SourceAddress = sourceAddress ?? string.Empty,
                Port = port
            });
        }

        public void Write(LogEntry entry)
        {
            if (entry.TimestampUtc == default(DateTime))
            {
                entry.TimestampUtc = DateTime.UtcNow;
            }

            lock (_sync)
            {
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(CurrentLogPath, _serializer.Serialize(entry) + Environment.NewLine, _utf8WithoutBom);
            }

            try
            {
                EntryWritten?.Invoke(entry);
            }
            catch
            {
                // UI notification failures must not interrupt listeners or firewall actions.
            }
        }

        public IReadOnlyList<LogEntry> ReadRecent(int maximumCount)
        {
            if (maximumCount < 1 || !File.Exists(CurrentLogPath))
            {
                return new List<LogEntry>();
            }

            var lines = new Queue<string>();
            using (var stream = new FileStream(CurrentLogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Enqueue(line);
                    if (lines.Count > maximumCount)
                    {
                        lines.Dequeue();
                    }
                }
            }

            var result = new List<LogEntry>();
            foreach (var line in lines)
            {
                try
                {
                    var entry = _serializer.Deserialize<LogEntry>(line);
                    if (entry != null)
                    {
                        result.Add(entry);
                    }
                }
                catch (ArgumentException)
                {
                    // Ignore a partially written or malformed line and retain other audit records.
                }
            }

            return result;
        }

        private string CurrentLogPath
        {
            get { return Path.Combine(LogDirectory, "honeypot-" + DateTime.Now.ToString("yyyyMMdd") + ".jsonl"); }
        }
    }
}
