using NexaIoT.Interfaces;
using NexaIoT.Models;
using NexaIoT.Services;

IDeviceRegistry registry = new DeviceRegistry();

Console.WriteLine("==================================");
Console.WriteLine("       NexaIoT Device Monitor");
Console.WriteLine("==================================");

registry.RegisterDevice(new MonitoredDevice("DEV-001", "Temperature Sensor", "192.168.1.10"));
registry.RegisterDevice(new MonitoredDevice("DEV-002", "Security Camera", "192.168.1.11"));

Console.WriteLine("\nRegistered devices:");
foreach (MonitoredDevice device in registry.GetRegisteredDevices())
{
    Console.WriteLine($"{device.Id,-10} {device.Name,-22} {device.IpAddress,-16} {device.Status}");
}

Console.WriteLine("\nDevices sorted by name:");
foreach (MonitoredDevice device in registry.GetDevicesSortedByName())
{
    Console.WriteLine($"{device.Name} ({device.Id})");
}
