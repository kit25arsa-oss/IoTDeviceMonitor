using NexaIoT.Infrastructure;
using NexaIoT.Models;

namespace NexaIoT.Tests
{
    public class ActivityLoggerTests : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), $"NexaIoT_Logs_{Guid.NewGuid():N}");
        private string LogPath => Path.Combine(_folder, "activity.txt");

        public void Dispose()
        {
            if (Directory.Exists(_folder))
                Directory.Delete(_folder, recursive: true);
        }

        [Fact]
        public void LogDeviceRegistered_AppendsTimestampedEntryWithoutIpAddress()
        {
            TxtActivityLogger logger = new(LogPath);
            NetworkDevice device = new("DEV-001", "Temp Sensor", "192.168.1.10");

            logger.LogDeviceRegistered(device);

            List<string> lines = logger.ReadLogs();
            string entry = Assert.Single(lines);
            Assert.Contains("REGISTERED", entry);
            Assert.Contains("DEV-001", entry);
            Assert.Contains("Temp Sensor", entry);
            Assert.DoesNotContain("192.168.1.10", entry);
        }

        [Fact]
        public void LogStatusChanged_AppendsEntriesPreservingPreviousLogs()
        {
            TxtActivityLogger logger = new(LogPath);
            NetworkDevice device = new("DEV-002", "Gateway", "10.0.0.5");

            logger.LogDeviceRegistered(device);
            logger.LogStatusChanged(device, ConnectionState.Offline, ConnectionState.Online);

            List<string> lines = logger.ReadLogs();
            Assert.Equal(2, lines.Count);
            Assert.Contains("REGISTERED", lines[0]);
            Assert.Contains("STATUS_CHANGED", lines[1]);
            Assert.Contains("Offline -> Online", lines[1]);
        }

        [Fact]
        public void ReadLogs_MissingLogFile_ReturnsEmptyList()
        {
            TxtActivityLogger logger = new(LogPath);

            List<string> lines = logger.ReadLogs();

            Assert.Empty(lines);
        }
    }
}
