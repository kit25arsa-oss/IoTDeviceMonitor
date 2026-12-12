using System;
using System.Collections.Generic;
using System.Linq;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Services
{
    /// <summary>Maintains the in-memory collection of registered IoT devices.</summary>
    public class DeviceRegistry : IDeviceRegistry
    {
        private readonly List<MonitoredDevice> devices = new();

        public void RegisterDevice(MonitoredDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);

            if (string.IsNullOrWhiteSpace(device.Id))
                throw new ArgumentException("Device ID cannot be empty.", nameof(device));

            if (devices.Exists(d =>
                string.Equals(d.Id, device.Id, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("A device with this ID already exists.");
            }

            devices.Add(device);
        }

        public List<MonitoredDevice> GetRegisteredDevices()
        {
            return new List<MonitoredDevice>(devices);
        }

        public MonitoredDevice? FindDeviceById(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
                return null;

            return devices.Find(d =>
                string.Equals(d.Id, deviceId, StringComparison.OrdinalIgnoreCase));
        }

        public void ChangeDeviceStatus(string deviceId, ConnectionState newStatus)
        {
            MonitoredDevice? device = FindDeviceById(deviceId);

            if (device is null)
                throw new KeyNotFoundException("Device not found.");

            if (!Enum.IsDefined(newStatus))
                throw new ArgumentOutOfRangeException(nameof(newStatus), "Unknown device status.");

            device.Status = newStatus;
        }

        public List<MonitoredDevice> GetDevicesSortedByName()
        {
            return devices
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
