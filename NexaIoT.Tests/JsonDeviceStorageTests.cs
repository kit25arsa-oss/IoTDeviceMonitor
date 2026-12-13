using NexaIoT.Infrastructure;
using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class JsonDeviceStorageTests : IDisposable
    {
        private readonly string _tempDirectory;
        private readonly string _jsonFilePath;

        public JsonDeviceStorageTests()
        {
            _tempDirectory = Path.Combine(Path.GetTempPath(), $"NexaIoT_Tests_{Guid.NewGuid():N}");
            _jsonFilePath = Path.Combine(_tempDirectory, "devices.json");
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDirectory))
            {
                Directory.Delete(_tempDirectory, recursive: true);
            }
        }

        // Verifies that saving and reloading derived NetworkDevice instances preserves
        // the runtime type, base properties, Protocol, and ConnectionState enum values.
        [Fact]
        public async Task SaveAndLoadDevicesAsync_DerivedNetworkDevices_PreservesTypeAndProperties()
        {
            JsonDeviceStorage storage = new(_jsonFilePath);
            MonitoredDevice onlineDevice = new NetworkDevice("DEV-001", "Temp Sensor", "192.168.1.10", "MQTT")
            {
                Status = ConnectionState.Online
            };
            MonitoredDevice maintenanceDevice = new NetworkDevice("DEV-002", "Camera", "192.168.1.11", "RTSP")
            {
                Status = ConnectionState.Maintenance
            };

            await storage.SaveDevicesAsync(new[] { onlineDevice, maintenanceDevice });
            List<MonitoredDevice> loaded = await storage.LoadDevicesAsync();

            Assert.Equal(2, loaded.Count);

            NetworkDevice first = Assert.IsType<NetworkDevice>(loaded[0]);
            Assert.Equal("DEV-001", first.Id);
            Assert.Equal("Temp Sensor", first.Name);
            Assert.Equal("192.168.1.10", first.IpAddress);
            Assert.Equal("MQTT", first.Protocol);
            Assert.Equal(ConnectionState.Online, first.Status);

            NetworkDevice second = Assert.IsType<NetworkDevice>(loaded[1]);
            Assert.Equal("DEV-002", second.Id);
            Assert.Equal("Camera", second.Name);
            Assert.Equal("192.168.1.11", second.IpAddress);
            Assert.Equal("RTSP", second.Protocol);
            Assert.Equal(ConnectionState.Maintenance, second.Status);
        }

        // Verifies that a legacy JSON file without a $type discriminator or Protocol
        // still loads safely as NetworkDevice without losing existing data.
        [Fact]
        public async Task LoadDevicesAsync_LegacyJsonWithoutTypeDiscriminator_LoadsAsNetworkDevice()
        {
            Directory.CreateDirectory(_tempDirectory);
            const string legacyJson = """
                [
                  {
                    "Id": "DEV-LEGACY",
                    "Name": "Legacy Thermostat",
                    "IpAddress": "192.168.1.50",
                    "Status": "Online"
                  }
                ]
                """;
            await File.WriteAllTextAsync(_jsonFilePath, legacyJson);

            JsonDeviceStorage storage = new(_jsonFilePath);
            DeviceRegistry registry = new(storage);
            await registry.LoadAsync();

            List<MonitoredDevice> loaded = registry.GetRegisteredDevices();
            MonitoredDevice device = Assert.Single(loaded);
            NetworkDevice networkDevice = Assert.IsType<NetworkDevice>(device);
            Assert.Equal("DEV-LEGACY", networkDevice.Id);
            Assert.Equal("Legacy Thermostat", networkDevice.Name);
            Assert.Equal("192.168.1.50", networkDevice.IpAddress);
            Assert.Equal("TCP/IP", networkDevice.Protocol);
            Assert.Equal(ConnectionState.Online, networkDevice.Status);
        }

        // Verifies that a missing or empty JSON file returns an empty list rather than throwing.
        [Fact]
        public async Task LoadDevicesAsync_MissingOrEmptyFile_ReturnsEmptyList()
        {
            JsonDeviceStorage storage = new(_jsonFilePath);

            List<MonitoredDevice> missingResult = await storage.LoadDevicesAsync();
            Assert.Empty(missingResult);

            Directory.CreateDirectory(_tempDirectory);
            await File.WriteAllTextAsync(_jsonFilePath, "   ");

            List<MonitoredDevice> emptyResult = await storage.LoadDevicesAsync();
            Assert.Empty(emptyResult);
        }

        // Verifies that corrupted JSON throws InvalidDataException, does not overwrite the file,
        // and blocks subsequent registry writes to protect existing data.
        [Fact]
        public async Task LoadAsync_CorruptedJson_ThrowsInvalidDataExceptionAndProtectsFile()
        {
            Directory.CreateDirectory(_tempDirectory);
            const string corruptedContent = "{not valid json";
            await File.WriteAllTextAsync(_jsonFilePath, corruptedContent);

            JsonDeviceStorage storage = new(_jsonFilePath);
            DeviceRegistry registry = new(storage);

            await Assert.ThrowsAsync<InvalidDataException>(() => registry.LoadAsync());

            Assert.Throws<InvalidOperationException>(() =>
                registry.RegisterDevice(new NetworkDevice("DEV-003", "Door Lock", "192.168.1.12")));

            string actualContent = await File.ReadAllTextAsync(_jsonFilePath);
            Assert.Equal(corruptedContent, actualContent);
        }

        // Verifies that DeviceRegistry.LoadAsync skips invalid records and case-insensitive duplicates
        // while still loading valid records.
        [Fact]
        public async Task LoadAsync_MixedValidInvalidAndDuplicateRecords_SkipsInvalidAndLoadsValid()
        {
            Directory.CreateDirectory(_tempDirectory);
            const string mixedJson = """
                [
                  null,
                  { "Id": "   ", "Name": "Blank ID", "IpAddress": "192.168.1.2", "Status": "Online" },
                  { "Id": "DEV-BAD1", "Name": "   ", "IpAddress": "192.168.1.3", "Status": "Online" },
                  { "Id": "DEV-BAD2", "Name": "Bad IP", "IpAddress": "not-an-ip", "Status": "Online" },
                  { "Id": "DEV-BAD3", "Name": "Bad Enum", "IpAddress": "192.168.1.4", "Status": 99 },
                  { "Id": "DEV-001", "Name": "Valid Sensor", "IpAddress": "192.168.1.10", "Status": "Online" },
                  { "Id": "dev-001", "Name": "Duplicate Case", "IpAddress": "192.168.1.11", "Status": "Offline" }
                ]
                """;
            await File.WriteAllTextAsync(_jsonFilePath, mixedJson);

            JsonDeviceStorage storage = new(_jsonFilePath);
            DeviceRegistry registry = new(storage);

            await registry.LoadAsync();

            List<MonitoredDevice> loaded = registry.GetRegisteredDevices();
            MonitoredDevice valid = Assert.Single(loaded);
            Assert.Equal("DEV-001", valid.Id);
            Assert.Equal("Valid Sensor", valid.Name);
            Assert.Equal(ConnectionState.Online, valid.Status);
            Assert.Contains(loaded, d => d.Id == "DEV-001");
        }
    }
}
