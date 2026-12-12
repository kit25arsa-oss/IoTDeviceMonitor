using System;
using System.IO;
using NexaIoT.Infrastructure;
using NexaIoT.Interfaces;
using NexaIoT.Presentation;
using NexaIoT.Services;

string dataFilePath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "NexaIoT",
    "devices.json");

IDeviceStorage storage = new JsonDeviceStorage(dataFilePath);
DeviceRegistry registry = new(storage);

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

ConsoleMenu menu = new(registry);
menu.Run();
