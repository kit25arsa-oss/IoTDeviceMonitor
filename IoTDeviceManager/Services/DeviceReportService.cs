using System;
using System.Collections.Generic;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Services
{
    /// <summary>Calculates summary statistics from the current device registry.</summary>
    public class DeviceReportService : IDeviceReportService
    {
        private readonly IDeviceRegistry _deviceRegistry;

        public DeviceReportService(IDeviceRegistry deviceRegistry)
        {
            ArgumentNullException.ThrowIfNull(deviceRegistry);
            _deviceRegistry = deviceRegistry;
        }

        public DeviceSummaryReport GenerateSummaryReport()
        {
            List<MonitoredDevice> devices = _deviceRegistry.GetRegisteredDevices();

            int onlineCount = 0;
            int offlineCount = 0;
            int maintenanceCount = 0;

            foreach (MonitoredDevice device in devices)
            {
                switch (device.Status)
                {
                    case ConnectionState.Online:
                        onlineCount++;
                        break;
                    case ConnectionState.Offline:
                        offlineCount++;
                        break;
                    case ConnectionState.Maintenance:
                        maintenanceCount++;
                        break;
                }
            }

            return new DeviceSummaryReport(devices.Count, onlineCount, offlineCount, maintenanceCount);
        }
    }
}
