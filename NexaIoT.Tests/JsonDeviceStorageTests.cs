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

        // Verifies that saving and reloading devices preserves ID, Name, IpAddress, and ConnectionState.
        [Fact]
        public async Task SaveAndLoadDevicesAsync_ValidDevices_PreservesAllPropertiesAndEnums()
        {
            JsonDeviceStorage storage = new(_jsonFilePath);
            MonitoredDevice onlineDevice = new("DEV-001", "Temp Sensor", "192.168.1.10")
            {
                Status = ConnectionState.Online
            };
            MonitoredDevice maintenanceDevice = new("DEV-002", "Camera", "192.168.1.11")
            {
                Status = ConnectionState.Maintenance
            };

            await storage.SaveDevicesAsync(new[] { onlineDevice, maintenanceDevice });
            List<MonitoredDevice> loaded = await storage.LoadDevicesAsync();

            Assert.Equal(2, loaded.Count);
            Assert.Equal("DEV-001", loaded[0].Id);
            Assert.Equal("Temp Sensor", loaded[0].Name);
            Assert.Equal("192.168.1.10", loaded[0].IpAddress);
            Assert.Equal(ConnectionState.Online, loaded[0].Status);

            Assert.Equal("DEV-002", loaded[1].Id);
            Assert.Equal("Camera", loaded[1].Name);
            Assert.Equal("192.168.1.11", loaded[1].IpAddress);
            Assert.Equal(ConnectionState.Maintenance, loaded[1].Status);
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
                registry.RegisterDevice(new MonitoredDevice("DEV-003", "Door Lock", "192.168.1.12")));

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
