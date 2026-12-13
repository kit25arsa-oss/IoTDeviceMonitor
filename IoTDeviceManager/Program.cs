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
catch (InvalidDataException ex)
{
    Console.WriteLine($"Warning: Could not load saved devices ({ex.Message})");
    Console.WriteLine("The existing file was left untouched to prevent data loss.");
}
catch (IOException ex)
{
    Console.WriteLine($"Warning: Could not read saved devices ({ex.Message})");
}
catch (UnauthorizedAccessException ex)
{
    Console.WriteLine($"Warning: Access denied when reading saved devices ({ex.Message})");
}

IDeviceReportService reportService = new DeviceReportService(registry);
ConsoleMenu menu = new(registry, reportService, activityLogger);
menu.Run();
