using NexaIoT.Infrastructure;
using NexaIoT.Interfaces;
using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class StorageSafetyTests : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), $"NexaIoT_Safety_{Guid.NewGuid():N}");
        private string FilePath => Path.Combine(_folder, "devices.json");

        public StorageSafetyTests() => Directory.CreateDirectory(_folder);

        public void Dispose() => Directory.Delete(_folder, recursive: true);

        private static NetworkDevice NewDevice() => new("NEW", "New Device", "10.0.0.2");

        // Storage that fails on load and records whether a save was attempted.
        private sealed class FailingStorage : IDeviceStorage
        {
            private readonly Exception _error;
            public int SaveCount { get; private set; }

            public FailingStorage(Exception error) => _error = error;

            public Task<List<MonitoredDevice>> LoadDevicesAsync() => Task.FromException<List<MonitoredDevice>>(_error);

            public Task SaveDevicesAsync(IEnumerable<MonitoredDevice> devices)
            {
                SaveCount++;
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task LoadAsync_IoError_BlocksSaving()
        {
            FailingStorage storage = new(new IOException("locked"));
            DeviceRegistry registry = new(storage);

            await Assert.ThrowsAsync<IOException>(() => registry.LoadAsync());

            Assert.Throws<InvalidOperationException>(() => registry.RegisterDevice(NewDevice()));
            Assert.Equal(0, storage.SaveCount);
        }

        [Fact]
        public async Task LoadAsync_AccessDenied_BlocksSaving()
        {
            FailingStorage storage = new(new UnauthorizedAccessException("denied"));
            DeviceRegistry registry = new(storage);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => registry.LoadAsync());

            Assert.Throws<InvalidOperationException>(() => registry.RegisterDevice(NewDevice()));
            Assert.Equal(0, storage.SaveCount);
        }

        [Fact]
        public async Task LoadAsync_LockedFile_LeavesFileUnchanged()
        {
            const string original = """[{"Id":"OLD","Name":"Old","IpAddress":"10.0.0.1","Status":"Online"}]""";
            await File.WriteAllTextAsync(FilePath, original);
            DeviceRegistry registry = new(new JsonDeviceStorage(FilePath));

            using (new FileStream(FilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                await Assert.ThrowsAsync<IOException>(() => registry.LoadAsync());
            }

            Assert.Throws<InvalidOperationException>(() => registry.RegisterDevice(NewDevice()));
            Assert.Equal(original, await File.ReadAllTextAsync(FilePath));
        }

        [Fact]
        public async Task LoadDevicesAsync_PathCannotBeRead_IsNotTreatedAsEmpty()
        {
            Directory.CreateDirectory(FilePath); // a folder where the file should be
            JsonDeviceStorage storage = new(FilePath);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => storage.LoadDevicesAsync());
        }

        // Loads the given file content, then checks that loading fails,
        // saving is blocked and the file is byte-for-byte unchanged.
        private async Task AssertRejectedAndPreservedAsync(string content)
        {
            await File.WriteAllTextAsync(FilePath, content);
            byte[] original = await File.ReadAllBytesAsync(FilePath);
            DeviceRegistry registry = new(new JsonDeviceStorage(FilePath));

            await Assert.ThrowsAsync<InvalidDataException>(() => registry.LoadAsync());

            Assert.NotNull(registry.SaveBlockedReason);
            Assert.Throws<InvalidOperationException>(() => registry.RegisterDevice(NewDevice()));
            Assert.Equal(original, await File.ReadAllBytesAsync(FilePath));
        }

        [Theory]
        [InlineData("[null]")]
        [InlineData("""[{"Id":"OK","Name":"Good","IpAddress":"10.0.0.1","Status":"Online"}, null]""")]
        public Task LoadAsync_NullEntry_BlocksSavingAndKeepsFile(string content)
        {
            return AssertRejectedAndPreservedAsync(content);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("\r\n\t")]
        public Task LoadAsync_ExistingBlankFile_BlocksSavingAndKeepsFile(string content)
        {
            return AssertRejectedAndPreservedAsync(content);
        }

        [Fact]
        public async Task LoadAsync_MissingFile_AllowsFirstRegistration()
        {
            DeviceRegistry registry = new(new JsonDeviceStorage(FilePath));

            await registry.LoadAsync();
            registry.RegisterDevice(NewDevice());

            Assert.Null(registry.SaveBlockedReason);
            Assert.True(File.Exists(FilePath));
        }

        // These are accepted by IPAddress.TryParse but not by the stricter validator.
        [Theory]
        [InlineData("5")]
        [InlineData("192.168.1")]
        [InlineData("192.168.01.1")]
        public async Task LoadAsync_IncompleteSavedIpAddress_BlocksSavingAndKeepsFile(string address)
        {
            string original = $$"""[{"Id":"OLD","Name":"Old","IpAddress":"{{address}}","Status":"Online"}]""";
            await File.WriteAllTextAsync(FilePath, original);
            DeviceRegistry registry = new(new JsonDeviceStorage(FilePath));

            await registry.LoadAsync();

            Assert.Empty(registry.GetRegisteredDevices());
            Assert.Throws<InvalidOperationException>(() => registry.RegisterDevice(NewDevice()));
            Assert.Equal(original, await File.ReadAllTextAsync(FilePath));
        }

        [Fact]
        public async Task LoadAsync_SkippedRecords_BlocksSavingAndKeepsFile()
        {
            const string original = """
                [
                  {"Id":"OK","Name":"Good","IpAddress":"10.0.0.1","Status":"Online"},
                  {"Id":"BAD","Name":"Bad","IpAddress":"not-an-ip","Status":"Online"}
                ]
                """;
            await File.WriteAllTextAsync(FilePath, original);
            DeviceRegistry registry = new(new JsonDeviceStorage(FilePath));

            await registry.LoadAsync();

            Assert.Single(registry.GetRegisteredDevices());
            Assert.NotNull(registry.SaveBlockedReason);
            Assert.Throws<InvalidOperationException>(() =>
                registry.ChangeDeviceStatus("OK", ConnectionState.Offline));
            Assert.Equal(original, await File.ReadAllTextAsync(FilePath));
        }

        private sealed class ToggleFailSaveStorage : IDeviceStorage
        {
            public bool FailOnSave { get; set; } = true;

            public Task<List<MonitoredDevice>> LoadDevicesAsync() =>
                Task.FromResult(new List<MonitoredDevice>());

            public Task SaveDevicesAsync(IEnumerable<MonitoredDevice> devices) =>
                FailOnSave
                    ? Task.FromException(new IOException("Disk full"))
                    : Task.CompletedTask;
        }

        [Fact]
        public void RegisterDevice_SaveFails_RollsBackInMemoryDevice()
        {
            DeviceRegistry registry = new(new ToggleFailSaveStorage { FailOnSave = true });

            Assert.Throws<IOException>(() => registry.RegisterDevice(NewDevice()));

            Assert.Empty(registry.GetRegisteredDevices());
            Assert.Null(registry.FindDeviceById("NEW"));
        }

        [Fact]
        public void ChangeDeviceStatus_SaveFails_RollsBackPreviousStatus()
        {
            ToggleFailSaveStorage storage = new() { FailOnSave = false };
            DeviceRegistry registry = new(storage);
            registry.RegisterDevice(NewDevice());

            storage.FailOnSave = true;

            Assert.Throws<IOException>(() =>
                registry.ChangeDeviceStatus("NEW", ConnectionState.Online));

            MonitoredDevice? device = registry.FindDeviceById("NEW");
            Assert.NotNull(device);
            Assert.Equal(ConnectionState.Offline, device.Status);
        }
    }
}
