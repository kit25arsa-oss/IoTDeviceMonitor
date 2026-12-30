using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        /// <summary>Explains why saving is disabled, or null when it is safe to save.</summary>
        public string? SaveBlockedReason { get; private set; }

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

            // Saving stays disabled unless the whole file is loaded. If reading throws
            // (locked, access denied, corrupted), this message remains in place.
            SaveBlockedReason = "Saving is disabled: the saved data file could not be loaded, " +
                "so it has been left unchanged. Fix the problem and restart.";

            List<MonitoredDevice> loadedDevices = await _deviceStorage.LoadDevicesAsync();
            devices.Clear();
            int skippedCount = 0;

            foreach (MonitoredDevice device in loadedDevices)
            {
                if (IsValidLoadedDevice(device) && FindDeviceById(device.Id) is null)
                {
                    devices.Add(device);
                }
                else
                {
                    skippedCount++;
                }
            }

            // Saving now would permanently delete the skipped records from the file.
            SaveBlockedReason = skippedCount == 0
                ? null
                : $"Saving is disabled: {skippedCount} invalid or duplicate record(s) were not loaded. " +
                  "Fix the data file and restart so they are not lost.";
        }

        public void RegisterDevice(MonitoredDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);
            EnsureStorageIsWritable();

            if (string.IsNullOrWhiteSpace(device.Id))
                throw new ArgumentException("Device ID cannot be empty.", nameof(device));

            if (!IpAddressValidator.IsValid(device.IpAddress))
                throw new ArgumentException("IP address is not valid.", nameof(device));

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

        /// <summary>
        /// Sorts a copy of the devices by name with a manual Bubble Sort, for comparison
        /// with the built-in LINQ sort above. Bubble Sort takes O(n^2) time.
        /// </summary>
        public List<MonitoredDevice> GetDevicesBubbleSortedByName()
        {
            List<MonitoredDevice> sorted = GetRegisteredDevices();

            for (int pass = 0; pass < sorted.Count - 1; pass++)
            {
                bool swapped = false;

                // After each pass the last 'pass' items are already in place.
                for (int i = 0; i < sorted.Count - 1 - pass; i++)
                {
                    if (StringComparer.OrdinalIgnoreCase.Compare(sorted[i].Name, sorted[i + 1].Name) > 0)
                    {
                        (sorted[i], sorted[i + 1]) = (sorted[i + 1], sorted[i]);
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }

            return sorted;
        }

        private static bool IsValidLoadedDevice(MonitoredDevice? device)
        {
            return device is not null
                && !string.IsNullOrWhiteSpace(device.Id)
                && !string.IsNullOrWhiteSpace(device.Name)
                && !string.IsNullOrWhiteSpace(device.IpAddress)
                && IpAddressValidator.IsValid(device.IpAddress)
                && Enum.IsDefined(device.Status);
        }

        private void EnsureStorageIsWritable()
        {
            if (SaveBlockedReason is not null)
            {
                throw new InvalidOperationException(SaveBlockedReason);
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
