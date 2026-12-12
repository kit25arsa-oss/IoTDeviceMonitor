using NexaIoT.Interfaces;
using NexaIoT.Presentation;
using NexaIoT.Services;

IDeviceRegistry registry = new DeviceRegistry();
ConsoleMenu menu = new(registry);
menu.Run();
