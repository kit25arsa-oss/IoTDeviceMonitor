using NexaIoT.Infrastructure;
using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class ReportExportTests : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), $"NexaIoT_Report_{Guid.NewGuid():N}");

        public void Dispose()
        {
            if (Directory.Exists(_folder)) Directory.Delete(_folder, recursive: true);
            if (File.Exists(_folder)) File.Delete(_folder);
        }

        [Fact]
        public void Export_RegisteredDevices_WritesCountsTimestampAndSummaryLines()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Sensor", "10.0.0.1", "MQTT"));
            registry.RegisterDevice(new NetworkDevice("DEV-002", "Camera", "10.0.0.2"));
            registry.ChangeDeviceStatus("DEV-001", ConnectionState.Online);
            DeviceSummaryReport report = new DeviceReportService(registry).GenerateSummaryReport();

            string path = new TxtReportExporter(_folder).Export(
                report, registry.GetRegisteredDevices(), new DateTime(2026, 1, 2, 3, 4, 5));

            string text = File.ReadAllText(path);
            Assert.Contains("NexaIoT Device Health Report", text);
            Assert.Contains("Generated: 2026-01-02 03:04:05", text);
            Assert.Contains("Total devices : 2", text);
            Assert.Contains("Online        : 1", text);
            Assert.Contains("Offline       : 1", text);
            Assert.Contains("Maintenance   : 0", text);
            Assert.Contains("[Network Device - MQTT]", text);
        }

        [Fact]
        public void Export_FolderCannotBeCreated_ThrowsIOException()
        {
            File.WriteAllText(_folder, "a file where the folder should be");
            TxtReportExporter exporter = new(_folder);

            Assert.Throws<IOException>(() => exporter.Export(
                new DeviceSummaryReport(0, 0, 0, 0), new List<MonitoredDevice>(), DateTime.Now));
        }
    }
}
