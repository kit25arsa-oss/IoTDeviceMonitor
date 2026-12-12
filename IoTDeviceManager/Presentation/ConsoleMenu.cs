using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Presentation
{
    /// <summary>Provides an interactive console user interface for managing IoT devices.</summary>
    public class ConsoleMenu
    {
        private readonly IDeviceRegistry _deviceRegistry;

        public ConsoleMenu(IDeviceRegistry deviceRegistry)
        {
            ArgumentNullException.ThrowIfNull(deviceRegistry);
            _deviceRegistry = deviceRegistry;
        }

        /// <summary>Starts the main menu loop until the user chooses to exit.</summary>
        public void Run()
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();
                Console.Write("Select an option (1-6): ");
                string? choice = Console.ReadLine()?.Trim();

                if (choice is null)
                {
                    break;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ViewAllDevices();
                        break;
                    case "2":
                        RegisterNewDevice();
                        break;
                    case "3":
                        SearchDeviceById();
                        break;
                    case "4":
                        UpdateDeviceStatus();
                        break;
                    case "5":
                        SortDevicesByName();
                        break;
                    case "6":
                        Console.WriteLine("Exiting NexaIoT. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please enter a number between 1 and 6.");
                        break;
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("NexaIoT – IoT Device Monitoring System");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. View all registered devices");
            Console.WriteLine("2. Register a new device");
            Console.WriteLine("3. Search for a device by ID");
            Console.WriteLine("4. Update device connection status");
            Console.WriteLine("5. Sort devices by name");
            Console.WriteLine("6. Exit");
            Console.WriteLine("------------------------------------------");
        }

        private void ViewAllDevices()
        {
            List<MonitoredDevice> devices = _deviceRegistry.GetRegisteredDevices();
            DisplayDeviceTable(devices, "Registered Devices", "No devices are currently registered.");
        }

        private void RegisterNewDevice()
        {
            string? id = PromptRequiredInput("Enter Device ID: ", "Device ID");
            if (id is null) return;

            string? name = PromptRequiredInput("Enter Device Name: ", "Device Name");
            if (name is null) return;

            string? ipAddress = PromptRequiredInput("Enter IP Address: ", "IP Address");
            if (ipAddress is null) return;

            if (!IPAddress.TryParse(ipAddress, out _))
            {
                Console.WriteLine("Invalid IP address format. Please enter a valid IPv4 or IPv6 address.");
                return;
            }

            try
            {
                MonitoredDevice device = new(id, name, ipAddress);
                _deviceRegistry.RegisterDevice(device);
                Console.WriteLine($"Device '{device.Name}' ({device.Id}) registered successfully.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Registration failed: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Failed to save device data: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Permission denied when saving device data: {ex.Message}");
            }
        }

        private void SearchDeviceById()
        {
            string? deviceId = PromptRequiredInput("Enter Device ID to search: ", "Device ID");
            if (deviceId is null) return;

            MonitoredDevice? device = _deviceRegistry.FindDeviceById(deviceId);
            if (device is null)
            {
                Console.WriteLine($"No device found with ID '{deviceId}'.");
                return;
            }

            Console.WriteLine("Device found:");
            Console.WriteLine($"  ID        : {device.Id}");
            Console.WriteLine($"  Name      : {device.Name}");
            Console.WriteLine($"  IP Address: {device.IpAddress}");
            Console.WriteLine($"  Status    : {device.Status}");
        }

        private void UpdateDeviceStatus()
        {
            string? deviceId = PromptRequiredInput("Enter Device ID to update: ", "Device ID");
            if (deviceId is null) return;

            Console.WriteLine("Select new connection status:");
            Console.WriteLine("  1. Online");
            Console.WriteLine("  2. Offline");
            Console.WriteLine("  3. Maintenance");
            Console.Write("Enter status choice (1-3): ");

            string? statusChoice = Console.ReadLine()?.Trim();
            ConnectionState? newStatus = statusChoice switch
            {
                "1" => ConnectionState.Online,
                "2" => ConnectionState.Offline,
                "3" => ConnectionState.Maintenance,
                _ => null
            };

            if (newStatus is null)
            {
                Console.WriteLine("Invalid status selection. Please choose 1, 2, or 3.");
                return;
            }

            try
            {
                _deviceRegistry.ChangeDeviceStatus(deviceId, newStatus.Value);
                Console.WriteLine($"Device '{deviceId}' status updated to {newStatus.Value}.");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine($"Update failed: {ex.Message}");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Invalid status: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Update failed: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Failed to save status change: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Permission denied when saving status change: {ex.Message}");
            }
        }

        private void SortDevicesByName()
        {
            List<MonitoredDevice> sortedDevices = _deviceRegistry.GetDevicesSortedByName();
            DisplayDeviceTable(sortedDevices, "Devices Sorted by Name", "No devices are currently registered.");
        }

        private static string? PromptRequiredInput(string prompt, string fieldName)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine($"{fieldName} cannot be empty.");
                return null;
            }

            return input;
        }

        private static void DisplayDeviceTable(List<MonitoredDevice> devices, string heading, string emptyMessage)
        {
            if (devices.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                return;
            }

            Console.WriteLine(heading);
            Console.WriteLine($"{"ID",-10} {"Name",-24} {"IP Address",-16} {"Status"}");
            Console.WriteLine(new string('-', 62));

            foreach (MonitoredDevice device in devices)
            {
                Console.WriteLine($"{device.Id,-10} {device.Name,-24} {device.IpAddress,-16} {device.Status}");
            }
        }
    }
}
