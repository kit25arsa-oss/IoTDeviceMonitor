using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class DeviceRegistryTests
    {
        // Verifies that a valid device is added to the registry with Offline as its default status.
        [Fact]
        public void RegisterDevice_ValidDevice_AddsDeviceWithDefaultOfflineStatus()
        {
            DeviceRegistry registry = new();
            MonitoredDevice device = new NetworkDevice("DEV-001", "Temperature Sensor", "192.168.1.10");

            registry.RegisterDevice(device);

            List<MonitoredDevice> registered = registry.GetRegisteredDevices();
            MonitoredDevice saved = Assert.Single(registered);
            Assert.Equal("DEV-001", saved.Id);
            Assert.Equal("Temperature Sensor", saved.Name);
            Assert.Equal("192.168.1.10", saved.IpAddress);
            Assert.Equal(ConnectionState.Offline, saved.Status);
        }

        // Verifies that registering a duplicate device ID (ignoring case) throws InvalidOperationException.
        [Fact]
        public void RegisterDevice_DuplicateIdDifferentCase_ThrowsInvalidOperationException()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Temperature Sensor", "192.168.1.10"));

            Assert.Throws<InvalidOperationException>(() =>
                registry.RegisterDevice(new NetworkDevice("dev-001", "Duplicate Sensor", "192.168.1.20")));

            Assert.Single(registry.GetRegisteredDevices());
        }

        // Verifies that FindDeviceById locates an existing device even when the ID casing differs.
        [Fact]
        public void FindDeviceById_ExistingDevice_ReturnsMatchingDevice()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Security Camera", "192.168.1.11"));

            MonitoredDevice? found = registry.FindDeviceById("dev-001");

            Assert.NotNull(found);
            Assert.Equal("DEV-001", found.Id);
            Assert.Equal("Security Camera", found.Name);
        }

        // Verifies that searching for a non-existent or blank device ID returns null.
        [Fact]
        public void FindDeviceById_MissingOrBlankId_ReturnsNull()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Security Camera", "192.168.1.11"));

            Assert.Null(registry.FindDeviceById("DEV-999"));
            Assert.Null(registry.FindDeviceById("   "));
        }

        // Verifies that ChangeDeviceStatus updates the target device's connection state.
        [Fact]
        public void ChangeDeviceStatus_ValidDeviceAndStatus_UpdatesStatus()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Smart Thermostat", "192.168.1.12"));

            registry.ChangeDeviceStatus("DEV-001", ConnectionState.Online);

            MonitoredDevice? updated = registry.FindDeviceById("DEV-001");
            Assert.NotNull(updated);
            Assert.Equal(ConnectionState.Online, updated.Status);
        }

        // Verifies that ChangeDeviceStatus throws KeyNotFoundException for unknown IDs
        // and ArgumentOutOfRangeException for undefined ConnectionState values.
        [Fact]
        public void ChangeDeviceStatus_UnknownDeviceOrInvalidStatus_ThrowsExpectedException()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Smart Thermostat", "192.168.1.12"));

            Assert.Throws<KeyNotFoundException>(() =>
                registry.ChangeDeviceStatus("DEV-999", ConnectionState.Online));

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                registry.ChangeDeviceStatus("DEV-001", (ConnectionState)999));
        }

        // Verifies that GetDevicesSortedByName returns registered devices in alphabetical order.
        [Fact]
        public void GetDevicesSortedByName_MultipleDevices_ReturnsAlphabeticalOrder()
        {
            DeviceRegistry registry = new();
            registry.RegisterDevice(new NetworkDevice("DEV-001", "Thermostat", "192.168.1.10"));
            registry.RegisterDevice(new NetworkDevice("DEV-002", "Air Sensor", "192.168.1.11"));
            registry.RegisterDevice(new NetworkDevice("DEV-003", "Camera", "192.168.1.12"));

            List<MonitoredDevice> sorted = registry.GetDevicesSortedByName();

            Assert.Equal(3, sorted.Count);
            Assert.Equal("Air Sensor", sorted[0].Name);
            Assert.Equal("Camera", sorted[1].Name);
            Assert.Equal("Thermostat", sorted[2].Name);
        }

        // Verifies inheritance from MonitoredDevice, runtime polymorphic dispatch, and IsMarkedOnline().
        [Fact]
        public void NetworkDevice_InheritsMonitoredDevice_DemonstratesPolymorphism()
        {
            NetworkDevice networkDevice = new("DEV-010", "Gateway Router", "192.168.1.1", "MQTT");
            MonitoredDevice polymorphicRef = networkDevice;

            Assert.IsAssignableFrom<MonitoredDevice>(networkDevice);
            Assert.Equal("Network Device", polymorphicRef.DeviceCategory);
            Assert.Contains("[Network Device - MQTT]", polymorphicRef.GetSummaryLine());

            Assert.False(networkDevice.IsMarkedOnline());
            polymorphicRef.Status = ConnectionState.Online;
            Assert.True(networkDevice.IsMarkedOnline());
        }
    }
}
