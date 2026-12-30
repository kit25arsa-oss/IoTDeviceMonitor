using System;
using System.IO;
using NexaIoT.Infrastructure;
using NexaIoT.Interfaces;
using NexaIoT.Presentation;
using NexaIoT.Services;

string appDataFolder = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "NexaIoT");

string dataFilePath = Path.Combine(appDataFolder, "devices.json");
string logFilePath = Path.Combine(appDataFolder, "activity.txt");

IDeviceStorage storage = new JsonDeviceStorage(dataFilePath);
IActivityLogger activityLogger = new TxtActivityLogger(logFilePath);
DeviceRegistry registry = new(storage, activityLogger);

try
{
    await registry.LoadAsync();
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
{
    Console.WriteLine($"Warning: Could not load saved devices ({ex.Message})");
}

if (registry.SaveBlockedReason is not null)
{
    Console.WriteLine(registry.SaveBlockedReason);
}

IDeviceReportService reportService = new DeviceReportService(registry);
IReportExporter reportExporter = new TxtReportExporter(Path.Combine(appDataFolder, "reports"));
ConsoleMenu menu = new(registry, reportService, activityLogger, reportExporter);
menu.Run();
