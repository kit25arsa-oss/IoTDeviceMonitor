using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class SortingTests
    {
        [Fact]
        public void BothSorts_EmptyRegistry_ReturnEmptyLists()
        {
            DeviceRegistry registry = new();

            Assert.Empty(registry.GetDevicesSortedByName());
            Assert.Empty(registry.GetDevicesBubbleSortedByName());
        }

        [Fact]
        public void BubbleSort_MultipleDevices_MatchesBuiltInSortAndKeepsOriginalOrder()
        {
            DeviceRegistry registry = new();
            string[] names = { "thermostat", "Camera", "air sensor", "Router", "camera" };
            for (int i = 0; i < names.Length; i++)
                registry.RegisterDevice(new NetworkDevice($"DEV-{i}", names[i], "10.0.0.1"));

            List<MonitoredDevice> bubble = registry.GetDevicesBubbleSortedByName();

            Assert.Equal(new[] { "air sensor", "Camera", "camera", "Router", "thermostat" },
                bubble.Select(d => d.Name));
            Assert.Equal(registry.GetDevicesSortedByName(), bubble);
            Assert.Equal(names, registry.GetRegisteredDevices().Select(d => d.Name));
        }
    }
}
