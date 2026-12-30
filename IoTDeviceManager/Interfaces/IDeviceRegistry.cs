using System.Collections.Generic;
using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    public interface IDeviceRegistry
    {
        string? SaveBlockedReason { get; }
        void RegisterDevice(MonitoredDevice device);
        List<MonitoredDevice> GetRegisteredDevices();
        MonitoredDevice? FindDeviceById(string deviceId);
        void ChangeDeviceStatus(string deviceId, ConnectionState newStatus);
        List<MonitoredDevice> GetDevicesSortedByName();
        List<MonitoredDevice> GetDevicesBubbleSortedByName();
    }
}
