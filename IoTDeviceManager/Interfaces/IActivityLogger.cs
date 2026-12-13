using System.Collections.Generic;
using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    /// <summary>Defines activity logging operations for device lifecycle events.</summary>
    public interface IActivityLogger
    {
        void LogDeviceRegistered(MonitoredDevice device);
        void LogStatusChanged(MonitoredDevice device, ConnectionState previousStatus, ConnectionState newStatus);
        List<string> ReadLogs();
    }
}
