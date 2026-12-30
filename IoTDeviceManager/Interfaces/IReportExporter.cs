using System;
using System.Collections.Generic;
using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    /// <summary>Defines export of a device health report.</summary>
    public interface IReportExporter
    {
        /// <summary>Writes the report and returns the full path of the created file.</summary>
        string Export(DeviceSummaryReport report, IEnumerable<MonitoredDevice> devices, DateTime generatedAt);
    }
}
