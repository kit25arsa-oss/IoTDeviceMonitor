using System.Collections.Generic;
using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    public interface IDeviceRegistry
    {
        void RegisterDevice(MonitoredDevice device);
        List<MonitoredDevice> GetRegisteredDevices();
        MonitoredDevice? FindDeviceById(string deviceId);
        void ChangeDeviceStatus(string deviceId, ConnectionState newStatus);
        List<MonitoredDevice> GetDevicesSortedByName();
    }
}
