using System.Collections.Generic;
using System.Threading.Tasks;
using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    /// <summary>Defines persistence operations for loading and saving monitored devices.</summary>
    public interface IDeviceStorage
    {
        Task<List<MonitoredDevice>> LoadDevicesAsync();
        Task SaveDevicesAsync(IEnumerable<MonitoredDevice> devices);
    }
}
