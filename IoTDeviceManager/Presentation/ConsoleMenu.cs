using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using NexaIoT.Interfaces;
using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Presentation
{
    /// <summary>Provides an interactive console user interface for managing IoT devices.</summary>
    public class ConsoleMenu
    {
        private readonly IDeviceRegistry _deviceRegistry;
        private readonly IDeviceReportService? _reportService;
        private readonly IActivityLogger? _activityLogger;
        private readonly IReportExporter? _reportExporter;

        public ConsoleMenu(
            IDeviceRegistry deviceRegistry,
            IDeviceReportService? reportService = null,
            IActivityLogger? activityLogger = null,
            IReportExporter? reportExporter = null)
        {
            ArgumentNullException.ThrowIfNull(deviceRegistry);
            _deviceRegistry = deviceRegistry;
            _reportService = reportService;
            _activityLogger = activityLogger;
            _reportExporter = reportExporter;
        }

        /// <summary>Starts the main menu loop until the user chooses to exit.</summary>
        public void Run()
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();
                Console.Write("Select an option (1-8): ");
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
                        ViewSummaryReport();
                        break;
                    case "7":
                        ViewActivityLog();
                        break;
                    case "8":
                        Console.WriteLine("Exiting NexaIoT. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid selection. Please enter a number between 1 and 8.");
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
            Console.WriteLine("6. View device summary report");
            Console.WriteLine("7. View activity log");
            Console.WriteLine("8. Exit");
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

            string? ipAddress;
            while (true)
            {
                // An empty entry cancels registration and returns to the menu.
                ipAddress = PromptRequiredInput("Enter IP Address (blank to cancel): ", "IP Address");
                if (ipAddress is null) return;
                if (IpAddressValidator.IsValid(ipAddress)) break;

                Console.WriteLine("Invalid IP address. Use IPv4 such as 192.168.1.10, or IPv6. Please try again.");
            }

            try
            {
                MonitoredDevice device = new NetworkDevice(id, name, ipAddress);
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
            Console.WriteLine($"  Category  : {device.DeviceCategory}");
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
            Console.WriteLine("  1. Built-in sort (LINQ OrderBy)");
            Console.WriteLine("  2. Manual Bubble Sort");
            Console.Write("Choose a sorting method (1-2): ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    DisplayDeviceTable(_deviceRegistry.GetDevicesSortedByName(),
                        "Devices Sorted by Name (built-in sort)", "No devices are currently registered.");
                    break;
                case "2":
                    DisplayDeviceTable(_deviceRegistry.GetDevicesBubbleSortedByName(),
                        "Devices Sorted by Name (Bubble Sort)", "No devices are currently registered.");
                    break;
                default:
                    Console.WriteLine("Invalid selection. Please choose 1 or 2.");
                    break;
            }
        }

        private void ViewSummaryReport()
        {
            if (_reportService is null)
            {
                Console.WriteLine("Summary report service is not configured.");
                return;
            }

            DeviceSummaryReport report = _reportService.GenerateSummaryReport();
            Console.WriteLine("Device Summary Report");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"  Total Devices : {report.TotalDevices}");
            Console.WriteLine($"  Online        : {report.OnlineCount}");
            Console.WriteLine($"  Offline       : {report.OfflineCount}");
            Console.WriteLine($"  Maintenance   : {report.MaintenanceCount}");

            OfferReportExport(report);
        }

        private void OfferReportExport(DeviceSummaryReport report)
        {
            if (_deviceRegistry.SaveBlockedReason is not null)
            {
                // The counts may be incomplete, so do not produce an official report.
                Console.WriteLine($"Export unavailable. {_deviceRegistry.SaveBlockedReason}");
                return;
            }

            if (_reportExporter is null) return;

            Console.Write("Export this report to a text file? (y/n): ");
            if (!string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase)) return;

            try
            {
                string path = _reportExporter.Export(report, _deviceRegistry.GetRegisteredDevices(), DateTime.Now);
                Console.WriteLine($"Report saved to: {path}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Could not export the report: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Permission denied when exporting the report: {ex.Message}");
            }
        }

        private void ViewActivityLog()
        {
            if (_activityLogger is null)
            {
                Console.WriteLine("Activity logger is not configured.");
                return;
            }

            List<string> entries = _activityLogger.ReadLogs();
            if (entries.Count == 0)
            {
                Console.WriteLine("No activity log entries recorded yet.");
                return;
            }

            Console.WriteLine("Activity Log");
            Console.WriteLine("------------------------------------------");
            foreach (string entry in entries)
            {
                Console.WriteLine(entry);
            }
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
            Console.WriteLine($"{"ID",-10} {"Name",-24} {"IP Address",-16} {"Status",-12} {"Category"}");
            Console.WriteLine(new string('-', 78));

            foreach (MonitoredDevice device in devices)
            {
                Console.WriteLine($"{device.Id,-10} {device.Name,-24} {device.IpAddress,-16} {device.Status,-12} {device.DeviceCategory}");
            }
        }
    }
}
