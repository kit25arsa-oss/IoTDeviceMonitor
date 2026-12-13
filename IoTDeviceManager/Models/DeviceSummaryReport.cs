namespace NexaIoT.Models
{
    /// <summary>Represents calculated device counts grouped by connection status.</summary>
    public class DeviceSummaryReport
    {
        public int TotalDevices { get; }
        public int OnlineCount { get; }
        public int OfflineCount { get; }
        public int MaintenanceCount { get; }

        public DeviceSummaryReport(int totalDevices, int onlineCount, int offlineCount, int maintenanceCount)
        {
            TotalDevices = totalDevices;
            OnlineCount = onlineCount;
            OfflineCount = offlineCount;
            MaintenanceCount = maintenanceCount;
        }
    }
}
