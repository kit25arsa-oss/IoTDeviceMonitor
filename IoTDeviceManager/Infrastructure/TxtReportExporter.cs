using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Infrastructure
{
    /// <summary>Exports the device health report to a new timestamped text file.</summary>
    public class TxtReportExporter : IReportExporter
    {
        private readonly string _folderPath;

        public TxtReportExporter(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Report folder cannot be empty.", nameof(folderPath));

            _folderPath = folderPath;
        }

        public string Export(DeviceSummaryReport report, IEnumerable<MonitoredDevice> devices, DateTime generatedAt)
        {
            ArgumentNullException.ThrowIfNull(report);
            ArgumentNullException.ThrowIfNull(devices);

            StringBuilder text = new();
            text.AppendLine("NexaIoT Device Health Report");
            text.AppendLine($"Generated: {generatedAt:yyyy-MM-dd HH:mm:ss}");
            text.AppendLine();
            text.AppendLine($"Total devices : {report.TotalDevices}");
            text.AppendLine($"Online        : {report.OnlineCount}");
            text.AppendLine($"Offline       : {report.OfflineCount}");
            text.AppendLine($"Maintenance   : {report.MaintenanceCount}");
            text.AppendLine();
            text.AppendLine("Devices");

            foreach (MonitoredDevice device in devices)
            {
                // Polymorphic call: the subclass decides what the line contains.
                text.AppendLine(device.GetSummaryLine());
            }

            Directory.CreateDirectory(_folderPath);
            string filePath = Path.GetFullPath(
                Path.Combine(_folderPath, $"health-report-{generatedAt:yyyyMMdd-HHmmss-fff}.txt"));
            File.WriteAllText(filePath, text.ToString());
            return filePath;
        }
    }
}
