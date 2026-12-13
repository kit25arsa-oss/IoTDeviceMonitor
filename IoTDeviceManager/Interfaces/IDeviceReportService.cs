using NexaIoT.Models;

namespace NexaIoT.Interfaces
{
    /// <summary>Defines summary report generation for registered IoT devices.</summary>
    public interface IDeviceReportService
    {
        DeviceSummaryReport GenerateSummaryReport();
    }
}
