using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Services
{
    /// <summary>Maintains the collection of registered IoT devices and persists changes when configured.</summary>
    public class DeviceRegistry : IDeviceRegistry
    {
        private readonly List<MonitoredDevice> devices = new();
        private readonly IDeviceStorage? _deviceStorage;
        private readonly IActivityLogger? _activityLogger;
        private bool _isStorageCorrupted;

        public DeviceRegistry(IDeviceStorage? deviceStorage = null, IActivityLogger? activityLogger = null)
        {
            _deviceStorage = deviceStorage;
            _activityLogger = activityLogger;
        }

        /// <summary>Loads previously saved devices from storage into memory.</summary>
        public async Task LoadAsync()
        {
            if (_deviceStorage is null)
            {
                return;
            }

            try
            {
                List<MonitoredDevice> loadedDevices = await _deviceStorage.LoadDevicesAsync();
                _isStorageCorrupted = false;
                devices.Clear();

                foreach (MonitoredDevice device in loadedDevices)
                {
                    if (!IsValidLoadedDevice(device))
                    {
                        continue;
                    }

                    if (!devices.Exists(d => string.Equals(d.Id, device.Id, StringComparison.OrdinalIgnoreCase)))
                    {
                        devices.Add(device);
                    }
                }
            }
            catch (InvalidDataException)
            {
                _isStorageCorrupted = true;
                throw;
            }
        }

        public void RegisterDevice(MonitoredDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);
            EnsureStorageIsWritable();

            if (string.IsNullOrWhiteSpace(device.Id))
                throw new ArgumentException("Device ID cannot be empty.", nameof(device));

            if (devices.Exists(d =>
                string.Equals(d.Id, device.Id, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("A device with this ID already exists.");
            }

            devices.Add(device);

            try
            {
                SaveChanges();
            }
            catch
            {
                devices.Remove(device);
                throw;
            }

            _activityLogger?.LogDeviceRegistered(device);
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
            EnsureStorageIsWritable();

            MonitoredDevice? device = FindDeviceById(deviceId);

            if (device is null)
                throw new KeyNotFoundException("Device not found.");

            if (!Enum.IsDefined(newStatus))
                throw new ArgumentOutOfRangeException(nameof(newStatus), "Unknown device status.");

            ConnectionState previousStatus = device.Status;
            device.Status = newStatus;

            try
            {
                SaveChanges();
            }
            catch
            {
                device.Status = previousStatus;
                throw;
            }

            _activityLogger?.LogStatusChanged(device, previousStatus, newStatus);
        }

        public List<MonitoredDevice> GetDevicesSortedByName()
        {
            return devices
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static bool IsValidLoadedDevice(MonitoredDevice? device)
        {
            return device is not null
                && !string.IsNullOrWhiteSpace(device.Id)
                && !string.IsNullOrWhiteSpace(device.Name)
                && !string.IsNullOrWhiteSpace(device.IpAddress)
                && IPAddress.TryParse(device.IpAddress, out _)
                && Enum.IsDefined(device.Status);
        }

        private void EnsureStorageIsWritable()
        {
            if (_isStorageCorrupted)
            {
                throw new InvalidOperationException(
                    "Cannot save changes because the existing data file is corrupted. Please fix or remove it first.");
            }
        }

        private void SaveChanges()
        {
            if (_deviceStorage is null)
            {
                return;
            }

            _deviceStorage.SaveDevicesAsync(devices).GetAwaiter().GetResult();
        }
    }
}
