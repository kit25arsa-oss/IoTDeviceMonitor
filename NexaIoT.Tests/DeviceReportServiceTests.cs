using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class DeviceReportServiceTests
    {
        // Verifies that summary counts accurately reflect Online, Offline, and Maintenance devices.
        [Fact]
        public void GenerateSummaryReport_MultipleStatuses_ReturnsAccurateCounts()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new MonitoredDevice("DEV-001", "Temp Sensor", "192.168.1.10"));
            registry.RegisterDevice(new MonitoredDevice("DEV-002", "Security Camera", "192.168.1.11"));
            registry.RegisterDevice(new MonitoredDevice("DEV-003", "Door Lock", "192.168.1.12"));
            registry.RegisterDevice(new MonitoredDevice("DEV-004", "Motion Sensor", "192.168.1.13"));

            registry.ChangeDeviceStatus("DEV-001", ConnectionState.Online);
            registry.ChangeDeviceStatus("DEV-002", ConnectionState.Online);
            registry.ChangeDeviceStatus("DEV-003", ConnectionState.Maintenance);

            DeviceReportService reportService = new(registry);
            DeviceSummaryReport report = reportService.GenerateSummaryReport();

            Assert.Equal(4, report.TotalDevices);
            Assert.Equal(2, report.OnlineCount);
            Assert.Equal(1, report.OfflineCount);
            Assert.Equal(1, report.MaintenanceCount);
        }

        // Verifies that an empty registry produces zero for all summary report counts.
        [Fact]
        public void GenerateSummaryReport_EmptyRegistry_ReturnsZeroCounts()
        {
            DeviceRegistry registry = new();
            DeviceReportService reportService = new(registry);

            DeviceSummaryReport report = reportService.GenerateSummaryReport();

            Assert.Equal(0, report.TotalDevices);
            Assert.Equal(0, report.OnlineCount);
            Assert.Equal(0, report.OfflineCount);
            Assert.Equal(0, report.MaintenanceCount);
        }
    }
}
