# NexaIoT — IoT Device Monitoring System

**NexaIoT** is a C# console application developed for the **CET2007** university assignment. It provides a structured foundation for registering, tracking, and managing IoT devices and their operational states.

---

## Purpose

The purpose of this application is to demonstrate clean object-oriented design and separation of concerns in C# while simulating an IoT device monitoring registry. It models individual IoT devices, tracks their connection states, and provides an in-memory registry for storing, listing, and sorting registered devices.

---

## Technologies Used

- **Language:** C# (with nullable reference types and implicit usings enabled)
- **Framework:** .NET 10 (`net10.0`)
- **IDE:** Visual Studio 2026
- **Version Control:** Git & GitHub

---

## Project Structure

```text
IoTDeviceMonitor/
├── IoTDeviceManager.slnx                  # Visual Studio solution file
├── README.md                              # Project documentation
├── .gitignore                             # Git ignore rules
├── .gitattributes                         # Git line-ending & attribute settings
└── IoTDeviceManager/
    ├── NexaIoT.csproj                     # .NET 10 project configuration
    ├── Program.cs                         # Application entry point (loads storage, logger, & starts menu)
    ├── Interfaces/
    │   ├── IActivityLogger.cs             # Contract for activity logging
    │   ├── IDeviceRegistry.cs             # Contract for device registry operations
    │   ├── IDeviceReportService.cs        # Contract for device summary reports
    │   └── IDeviceStorage.cs              # Contract for device persistence
    ├── Models/
    │   ├── ConnectionState.cs             # Enum for device operational states
    │   ├── DeviceSummaryReport.cs         # Model holding calculated status counts
    │   └── MonitoredDevice.cs             # Model representing an IoT device
    ├── Services/
    │   ├── DeviceRegistry.cs              # Device registry with persistence & logging support
    │   └── DeviceReportService.cs         # Calculates device summary reports
    ├── Infrastructure/
    │   ├── JsonDeviceStorage.cs           # System.Text.Json file persistence
    │   └── TxtActivityLogger.cs           # Plain-text activity log writer/reader
    └── Presentation/
        └── ConsoleMenu.cs                 # Interactive 8-option console user interface
```

### Main Types & Responsibilities

| Type | Namespace | Purpose |
| --- | --- | --- |
| `Program` | *(top-level statements)* | Entry point that configures `JsonDeviceStorage`, `TxtActivityLogger`, `DeviceRegistry`, `DeviceReportService`, and runs `ConsoleMenu`. |
| `MonitoredDevice` | `NexaIoT.Models` | Represents an IoT device with `Id`, `Name`, `IpAddress`, and `Status`. |
| `ConnectionState` | `NexaIoT.Models` | Enumerates the operational states of a device (`Online`, `Offline`, `Maintenance`). |
| `DeviceSummaryReport` | `NexaIoT.Models` | Stores calculated totals (`TotalDevices`, `OnlineCount`, `OfflineCount`, `MaintenanceCount`). |
| `IDeviceRegistry` | `NexaIoT.Interfaces` | Defines the operations supported by the device registry (register, list, find by ID, change status, sort by name). |
| `IDeviceStorage` | `NexaIoT.Interfaces` | Defines asynchronous `LoadDevicesAsync` and `SaveDevicesAsync` persistence operations. |
| `IActivityLogger` | `NexaIoT.Interfaces` | Defines activity logging and log-reading operations for registrations and status changes. |
| `IDeviceReportService` | `NexaIoT.Interfaces` | Defines summary report generation from the device registry. |
| `DeviceRegistry` | `NexaIoT.Services` | Implements `IDeviceRegistry`, persists changes via `IDeviceStorage`, and logs events via `IActivityLogger`. |
| `DeviceReportService` | `NexaIoT.Services` | Implements `IDeviceReportService` to calculate live device counts by status. |
| `JsonDeviceStorage` | `NexaIoT.Infrastructure` | Implements `IDeviceStorage` using `System.Text.Json` to read and write devices to a JSON file. |
| `TxtActivityLogger` | `NexaIoT.Infrastructure` | Implements `IActivityLogger` to append timestamped events to a `.txt` log file. |
| `ConsoleMenu` | `NexaIoT.Presentation` | Provides the interactive 8-option console menu using `IDeviceRegistry`, `IDeviceReportService`, and `IActivityLogger`. |

---

## Implemented Functionality

The following core features are currently implemented and working:

- **IoT Device Model (`MonitoredDevice`):** Stores each device's ID, name, IP address, and current connection status (defaults to `Offline`).
- **Device Registration (`RegisterDevice`):** Adds new `MonitoredDevice` instances to the in-memory registry.
- **Duplicate Device ID Prevention:** Rejects registering a device if another device with the same ID (case-insensitive) already exists (`InvalidOperationException`).
- **Input Validation:** Validates against null device objects (`ArgumentNullException`), empty/whitespace device IDs (`ArgumentException`), unknown device IDs when updating status (`KeyNotFoundException`), and undefined `ConnectionState` enum values (`ArgumentOutOfRangeException`).
- **Device Lookup (`FindDeviceById`):** Searches registered devices by ID (case-insensitive) and returns `null` if the ID is empty or not found.
- **Device Status (`ConnectionState` & `ChangeDeviceStatus`):** Supports `Online`, `Offline`, and `Maintenance` states and updating a device's status by ID.
- **Device Listing (`GetRegisteredDevices`):** Retrieves a copy of all currently registered devices for display.
- **Sorting Devices by Name (`GetDevicesSortedByName`):** Returns the registered devices ordered alphabetically by device name (case-insensitive).
- **Interactive Console Menu (`ConsoleMenu`):** Provides an 8-option menu loop for viewing, registering, searching, updating status, sorting, viewing summary reports, viewing the activity log, and exiting cleanly.
- **JSON Data Persistence (`JsonDeviceStorage`):** Automatically saves and loads registered devices using `System.Text.Json` so device data persists across application restarts.
- **TXT Activity Logging (`TxtActivityLogger`):** Appends timestamped registration and status-change events (without sensitive information such as IP addresses) to a `.txt` log file after successful persistence.
- **Device Summary Reports (`DeviceReportService`):** Calculates and displays live counts for total, `Online`, `Offline`, and `Maintenance` devices from the current registry.

---

## Data Storage Locations

Application data is stored in the user's local application data folder so it persists between runs without cluttering the source repository:

- **Device Data (JSON):** `%LocalAppData%\NexaIoT\devices.json`
- **Activity Log (TXT):** `%LocalAppData%\NexaIoT\activity.txt`

*(For example: `C:\Users\<username>\AppData\Local\NexaIoT\` on Windows.)*

### How Loading and Saving Work

- **Startup Loading:** When the application starts, `Program.cs` calls `await registry.LoadAsync()`, which reads `devices.json` via `JsonDeviceStorage.LoadDevicesAsync()`.
  - If the file or folder does not exist yet (first-time launch) or the file is empty, it starts cleanly with an empty device list.
  - If the file contains invalid/corrupted JSON, `JsonDeviceStorage` throws `InvalidDataException`, `Program.cs` displays a warning, and the corrupted file is **not overwritten** so data is not lost.
- **Automatic Saving:** Whenever a device is registered (`RegisterDevice`) or its status is updated (`ChangeDeviceStatus`), `DeviceRegistry` saves the updated list via `JsonDeviceStorage.SaveDevicesAsync()`.
  - `SaveDevicesAsync` creates the `NexaIoT` directory if needed, writes formatted JSON (with enum names such as `"Online"` / `"Offline"` / `"Maintenance"`) to a temporary `.tmp` file, and replaces `devices.json` atomically.

---

## Opening and Running in Visual Studio 2026

1. Open **Visual Studio 2026**.
2. Select **Open a project or solution**.
3. Browse to your cloned repository folder and open `IoTDeviceManager.slnx`.
4. Ensure **NexaIoT** is set as the startup project.
5. Press **F5** (Run with Debugging) or **Ctrl+F5** (Run without Debugging) to build and launch the console application.

*(Alternatively, you can run `dotnet run --project IoTDeviceManager/NexaIoT.csproj` from a terminal in the repository root.)*

---

## Planned Features (Not Yet Implemented)

The following features are planned for future development and are **not yet implemented**:

- **Unit Testing:** Automated unit tests to verify `DeviceRegistry`, `DeviceReportService`, `JsonDeviceStorage`, `TxtActivityLogger`, and `MonitoredDevice` behaviour.
