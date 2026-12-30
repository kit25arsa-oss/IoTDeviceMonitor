# NexaIoT — IoT Device Monitoring System

**NexaIoT** is a C# console application developed for the **CET2007** university assignment. It provides a structured foundation for registering, tracking, and managing IoT devices and their operational states.

---

## Purpose

The purpose of this application is to demonstrate clean object-oriented design and separation of concerns in C# while simulating an IoT device monitoring registry. It models individual IoT devices, tracks their connection states, and provides a registry for storing, listing, searching, and sorting registered devices, saved to a JSON file.

---

## Technologies Used

- **Language:** C# (with nullable reference types and implicit usings enabled)
- **Framework:** .NET 10 (`net10.0`)
- **Testing:** xUnit (`2.9.3`), `xunit.runner.visualstudio` (`3.1.4`), `Microsoft.NET.Test.Sdk` (`17.14.1`)
- **IDE:** Visual Studio 2026
- **Version Control:** Git & GitHub

---

## Project Structure

```text
IoTDeviceMonitor/
├── IoTDeviceManager.slnx                  # Visual Studio solution file
├── IoTDeviceManager.sln                   # Same solution in classic .sln format
├── README.md                              # Project documentation
├── .gitignore                             # Git ignore rules
├── .gitattributes                         # Git line-ending & attribute settings
├── IoTDeviceManager/
│   ├── NexaIoT.csproj                     # .NET 10 project configuration
│   ├── Program.cs                         # Application entry point (loads storage, logger, & starts menu)
│   ├── Interfaces/
│   │   ├── IActivityLogger.cs             # Contract for activity logging
│   │   ├── IDeviceRegistry.cs             # Contract for device registry operations
│   │   ├── IDeviceReportService.cs        # Contract for device summary reports
│   │   ├── IReportExporter.cs             # Contract for exporting the health report
│   │   └── IDeviceStorage.cs              # Contract for device persistence
│   ├── Models/
│   │   ├── ConnectionState.cs             # Enum for device operational states
│   │   ├── DeviceSummaryReport.cs         # Model holding calculated status counts
│   │   ├── MonitoredDevice.cs             # Abstract base class for monitored IoT devices
│   │   └── NetworkDevice.cs               # Concrete network device subclass (Protocol, IsMarkedOnline)
│   ├── Services/
│   │   ├── DeviceRegistry.cs              # Device registry with persistence & logging support
│   │   ├── DeviceReportService.cs         # Calculates device summary reports
│   │   └── IpAddressValidator.cs          # Checks for a complete IPv4 or IPv6 address
│   ├── Infrastructure/
│   │   ├── JsonDeviceStorage.cs           # System.Text.Json file persistence
│   │   ├── TxtActivityLogger.cs           # Plain-text activity log writer/reader
│   │   └── TxtReportExporter.cs           # Writes the health report to a text file
│   └── Presentation/
│       └── ConsoleMenu.cs                 # Interactive 8-option console user interface
└── NexaIoT.Tests/
    ├── NexaIoT.Tests.csproj               # xUnit test project targeting .NET 10
    ├── DeviceRegistryTests.cs             # Unit tests for registration, lookup, status & sorting
    ├── DeviceReportServiceTests.cs        # Unit tests for summary report calculations
    ├── JsonDeviceStorageTests.cs          # Unit tests for JSON persistence & error protection
    ├── StorageSafetyTests.cs              # Unit tests for failed and partial loads
    ├── IpAddressValidatorTests.cs         # Unit tests for IP address validation
    ├── ReportExportTests.cs               # Unit tests for report export
    └── SortingTests.cs                    # Unit tests for both sorting methods
```

### Main Types & Responsibilities

| Type | Namespace | Purpose |
| --- | --- | --- |
| `Program` | *(top-level statements)* | Entry point that configures `JsonDeviceStorage`, `TxtActivityLogger`, `DeviceRegistry`, `DeviceReportService`, and runs `ConsoleMenu`. |
| `MonitoredDevice` | `NexaIoT.Models` | Abstract base class defining `Id`, `Name`, `IpAddress`, `Status`, `abstract DeviceCategory`, and `virtual GetSummaryLine()`. |
| `NetworkDevice` | `NexaIoT.Models` | Concrete subclass of `MonitoredDevice` adding `Protocol` (default `"TCP/IP"`), `IsMarkedOnline()`, and overriding `DeviceCategory` and `GetSummaryLine()`. |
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
| `DeviceRegistryTests` | `NexaIoT.Tests` | Verifies device registration, duplicate ID rejection, searching, status updates, and sorting. |
| `DeviceReportServiceTests` | `NexaIoT.Tests` | Verifies summary report counts for empty and populated registries. |
| `JsonDeviceStorageTests` | `NexaIoT.Tests` | Verifies JSON save/load, missing/empty/corrupted file handling, and invalid record skipping using temp directories. |

---

## Implemented Functionality

The following core features are currently implemented and working:

- **IoT Device Model (`MonitoredDevice` & `NetworkDevice`):** Uses an abstract `MonitoredDevice` base class (`Id`, `Name`, `IpAddress`, `Status`) and concrete `NetworkDevice` subclass (`Protocol`, `IsMarkedOnline()`, overridden `DeviceCategory` and `GetSummaryLine()`).
- **Device Registration (`RegisterDevice`):** Adds new `MonitoredDevice` instances to the in-memory registry.
- **Duplicate Device ID Prevention:** Rejects registering a device if another device with the same ID (case-insensitive) already exists (`InvalidOperationException`).
- **Input Validation:** Validates against null device objects (`ArgumentNullException`), empty/whitespace device IDs (`ArgumentException`), unknown device IDs when updating status (`KeyNotFoundException`), and undefined `ConnectionState` enum values (`ArgumentOutOfRangeException`).
- **Device Lookup (`FindDeviceById`):** Searches registered devices by ID (case-insensitive) and returns `null` if the ID is empty or not found.
- **Device Status (`ConnectionState` & `ChangeDeviceStatus`):** Supports `Online`, `Offline`, and `Maintenance` states and updating a device's status by ID.
- **Device Listing (`GetRegisteredDevices`):** Retrieves a copy of all currently registered devices for display.
- **Sorting Devices by Name:** Two case-insensitive methods can be compared from the menu: the built-in LINQ `OrderBy` (`GetDevicesSortedByName`, O(n log n)) and a manual Bubble Sort (`GetDevicesBubbleSortedByName`, O(n²), written out to show how sorting works).
- **Health Report Export (`TxtReportExporter`):** From the summary report, saves the counts, a timestamp, and each device's `GetSummaryLine()` to `%LocalAppData%\NexaIoT\reports\`.
- **IP Address Validation:** Requires four numbers for IPv4 (or a valid IPv6 address) and lets the user try again.
- **Interactive Console Menu (`ConsoleMenu`):** Provides an 8-option menu loop for viewing, registering, searching, updating status, sorting, viewing summary reports, viewing the activity log, and exiting cleanly.
- **JSON Data Persistence (`JsonDeviceStorage`):** Automatically saves and loads registered devices using `System.Text.Json` so device data persists across application restarts.
- **TXT Activity Logging (`TxtActivityLogger`):** Appends timestamped registration and status-change events (without sensitive information such as IP addresses) to a `.txt` log file after successful persistence.
- **Device Summary Reports (`DeviceReportService`):** Calculates and displays live counts for total, `Online`, `Offline`, and `Maintenance` devices from the current registry.
- **Automated Unit Testing (`NexaIoT.Tests`):** Verifies core registry, reporting, and JSON persistence behaviour using xUnit without touching real user data.

---

## Object-Oriented Design (OOP Concepts)

NexaIoT demonstrates all five core OOP principles:

- **Encapsulation:** `DeviceRegistry` keeps its `devices` list `private` and exposes `SaveBlockedReason` with a `private set`, enforcing controlled operations (`RegisterDevice`, `ChangeDeviceStatus`) with validation. `DeviceSummaryReport` exposes read-only (`get`-only) properties.
- **Abstraction:** `MonitoredDevice` is an `abstract` base class defining the common device contract (`abstract string DeviceCategory`), while interfaces (`IDeviceRegistry`, `IDeviceStorage`, `IActivityLogger`, `IDeviceReportService`, `IReportExporter`) hide implementation details.
- **Inheritance:** `NetworkDevice` inherits `Id`, `Name`, `IpAddress`, `Status`, and constructor initialization from `MonitoredDevice`, and adds `Protocol` and `IsMarkedOnline()`.
- **Interfaces & Dependency Injection:** `DeviceRegistry`, `DeviceReportService`, `JsonDeviceStorage`, `TxtActivityLogger`, and `ConsoleMenu` communicate through interfaces injected via constructors in `Program.cs`.
- **Runtime Polymorphism:** `DeviceRegistry`, `DeviceReportService`, `JsonDeviceStorage`, `TxtActivityLogger`, and `ConsoleMenu` work with `MonitoredDevice` references that hold `NetworkDevice` instances at runtime; accessing `device.DeviceCategory` or `device.GetSummaryLine()` dispatches to `NetworkDevice`'s overridden implementations.

---

## Data Storage Locations

Application data is stored in the user's local application data folder so it persists between runs without cluttering the source repository:

- **Device Data (JSON):** `%LocalAppData%\NexaIoT\devices.json`
- **Activity Log (TXT):** `%LocalAppData%\NexaIoT\activity.txt`
- **Exported Health Reports (TXT):** `%LocalAppData%\NexaIoT\reports\health-report-*.txt`

*(For example: `C:\Users\<username>\AppData\Local\NexaIoT\` on Windows.)*

### How Loading and Saving Work

- **Startup Loading:** When the application starts, `Program.cs` calls `await registry.LoadAsync()`, which parses `devices.json` via `JsonDeviceStorage.LoadDevicesAsync()` using `JsonDocument`.
  - Polymorphic records containing a `"$type": "network"` discriminator are restored as `NetworkDevice` instances with their saved `Protocol` and `Status`.
  - Legacy JSON records created before inheritance (without a `"$type"` discriminator) are safely loaded as `NetworkDevice` instances (defaulting `Protocol` to `"TCP/IP"`) so existing user data is never lost.
  - If the file or folder does not exist yet (first-time launch), it starts cleanly with an empty device list. An existing empty file, or a `null` entry in the list, is treated as corrupted.
  - If the file is corrupted, locked, or access is denied, `Program.cs` displays a warning and saving is **disabled**, so the file is not overwritten.
  - If any record is invalid or a duplicate, the valid records are shown but saving is disabled until the file is fixed.
- **Automatic Saving:** Whenever a device is registered (`RegisterDevice`) or its status is updated (`ChangeDeviceStatus`), `DeviceRegistry` saves the updated list via `JsonDeviceStorage.SaveDevicesAsync()`.
  - `SaveDevicesAsync` creates the `NexaIoT` directory if needed, writes formatted JSON (including `"$type": "network"` and enum names such as `"Online"` / `"Offline"` / `"Maintenance"`) to a temporary `.tmp` file, and replaces `devices.json` atomically.

---

## Opening and Running in Visual Studio 2026

1. Open **Visual Studio 2026**.
2. Select **Open a project or solution**.
3. Browse to your cloned repository folder and open `IoTDeviceManager.slnx`.
4. Ensure **NexaIoT** is set as the startup project.
5. Press **F5** (Run with Debugging) or **Ctrl+F5** (Run without Debugging) to build and launch the console application.

*(Alternatively, you can build and run from a terminal in the repository root:)*

```powershell
dotnet build IoTDeviceManager.slnx
dotnet run --project IoTDeviceManager/NexaIoT.csproj
```

---

## Automated Unit Testing (`NexaIoT.Tests`)

The `NexaIoT.Tests` project provides automated unit tests to verify the core business logic, summary reporting, and JSON persistence in isolation. All file-based tests use temporary directories under `Path.GetTempPath()` and clean up afterward, so real application data in `%LocalAppData%\NexaIoT` is never modified.

### Testing Framework & Packages

- **xUnit:** `2.9.3`
- **xunit.runner.visualstudio:** `3.1.4`
- **Microsoft.NET.Test.Sdk:** `17.14.1`

### Test Files & Coverage

- **`DeviceRegistryTests.cs`:** Tests valid device registration (default `Offline` status), case-insensitive duplicate ID rejection, existing and missing/blank ID lookups, status updates, invalid status / unknown ID exceptions, alphabetical sorting, and `MonitoredDevice` / `NetworkDevice` inheritance and runtime polymorphism.
- **`DeviceReportServiceTests.cs`:** Tests summary count calculations across `Online`, `Offline`, and `Maintenance` devices, as well as zero counts on an empty registry.
- **`JsonDeviceStorageTests.cs`:** Tests saving and reloading derived `NetworkDevice` instances (preserving runtime type, `Protocol`, and enum values), legacy JSON compatibility without `$type`, missing file handling, corrupted JSON protection (`InvalidDataException` without overwriting), and skipping invalid or duplicate records during `LoadAsync()`.
- **`StorageSafetyTests.cs`:** Tests that locked, unreadable, or partly invalid data files are never overwritten.
- **`IpAddressValidatorTests.cs`:** Tests complete, incomplete, and malformed IP addresses.
- **`ReportExportTests.cs`:** Tests report contents and export failure.
- **`SortingTests.cs`:** Tests both sorting methods on empty and multiple-device registries.

### Running the Tests

From the repository root, run:

```powershell
dotnet test IoTDeviceManager.slnx
```

**Latest Verified Test Result:** `49 passed, 0 failed, 0 skipped` (Total: 49 across 7 test files). You can also run the tests in Visual Studio Test Explorer.
