using System;
using System.Collections.Generic;
using System.IO;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Infrastructure
{
    /// <summary>Appends timestamped device activity events to a plain-text log file.</summary>
    public class TxtActivityLogger : IActivityLogger
    {
        private readonly string _filePath;

        public string FilePath => _filePath;

        public TxtActivityLogger(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Log file path cannot be empty.", nameof(filePath));

            _filePath = filePath;
        }

        public void LogDeviceRegistered(MonitoredDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);

            string entry =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] REGISTERED | ID: {device.Id} | Name: {device.Name} | Status: {device.Status}";
            AppendEntry(entry);
        }

        public void LogStatusChanged(MonitoredDevice device, ConnectionState previousStatus, ConnectionState newStatus)
        {
            ArgumentNullException.ThrowIfNull(device);

            string entry =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] STATUS_CHANGED | ID: {device.Id} | Name: {device.Name} | {previousStatus} -> {newStatus}";
            AppendEntry(entry);
        }

        public List<string> ReadLogs()
        {
            if (!File.Exists(_filePath))
            {
                return new List<string>();
            }

            try
            {
                return new List<string>(File.ReadAllLines(_filePath));
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine($"Warning: Could not read activity log ({ex.Message})");
                return new List<string>();
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"Warning: Access denied when reading activity log ({ex.Message})");
                return new List<string>();
            }
        }

        private void AppendEntry(string entry)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.AppendAllText(_filePath, entry + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.Error.WriteLine($"Warning: Could not write to activity log ({ex.Message})");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.Error.WriteLine($"Warning: Access denied when writing to activity log ({ex.Message})");
            }
        }
    }
}
