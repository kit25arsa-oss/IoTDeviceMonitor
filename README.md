# NexaIoT — IoT Device Monitoring System

[![.NET CI](https://github.com/kit25arsa-oss/IoTDeviceMonitor/actions/workflows/dotnet-ci.yml/badge.svg)](https://github.com/kit25arsa-oss/IoTDeviceMonitor/actions/workflows/dotnet-ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)
![Tests](https://img.shields.io/badge/xUnit-57%20passed-brightgreen)

**NexaIoT** is a C# (.NET 10) console application built for the **CET2007** assignment. It models, registers, validates, persists, logs, sorts, and reports on IoT devices using a layered, interface-driven architecture and is backed by **57 automated xUnit tests**.

---

## Key Features

- **Device Hierarchy & Polymorphism:** Abstract `MonitoredDevice` base class and concrete `NetworkDevice` subclass (`Protocol`, `IsMarkedOnline()`, overridden `DeviceCategory` and `GetSummaryLine()`).
- **8-Option Interactive Console Menu (`ConsoleMenu`):** View devices, register devices, search by ID, update status (`Online`, `Offline`, `Maintenance`), sort by name, view summary reports, view activity logs, and exit cleanly.
- **Strict Validation:** Case-insensitive duplicate ID rejection and complete IPv4/IPv6 validation via `IpAddressValidator`.
- **Safe JSON Persistence (`JsonDeviceStorage`):** Atomic `.tmp` writes with `System.Text.Json`, `"$type": "network"` polymorphic support, legacy JSON backward compatibility, and `SaveBlockedReason` protection against overwriting corrupted or unreadable files.
- **TXT Activity Logging (`TxtActivityLogger`):** Appends timestamped registration and status-change events (without logging IP addresses) after successful JSON saves.
- **Health Summary & TXT Report Export (`DeviceReportService`, `TxtReportExporter`):** Computes live counts by status and exports timestamped `.txt` reports.
- **Sorting Comparison:** Compares built-in LINQ `OrderBy` (O(n log n)) and manual Bubble Sort (O(n²)).

For detailed design notes, OOP concepts, and storage safety rules, see **[Architecture & Design](docs/ARCHITECTURE.md)**.

---

## Screenshots

| Device Registration | Bubble Sort |
| --- | --- |
| ![Device Registration](docs/images/01_Device_Registration.png) | ![Bubble Sort](docs/images/04_Bubble_Sort.png) |

| Device Summary Report | Automated Unit Tests (57 Passed) |
| --- | --- |
| ![Device Summary Report](docs/images/09_Device_Summary_Report.png) | ![57 Passing Unit Tests](docs/images/01_Unit_Tests_57_Passed.png) |

---

## UML Diagrams

- **UML Class Diagram:** [PNG](docs/uml/01_NexaIoT_Class_Diagram.png) | [SVG](docs/uml/01_NexaIoT_Class_Diagram.svg) | [Mermaid](docs/uml/01_NexaIoT_Class_Diagram.mmd)
- **UML Sequence Diagram (Register Device):** [PNG](docs/uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.png) | [SVG](docs/uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.svg) | [Mermaid](docs/uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.mmd)

![NexaIoT UML Class Diagram](docs/uml/01_NexaIoT_Class_Diagram.png)

![NexaIoT UML Sequence Diagram](docs/uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.png)

---

## Project Structure

```text
IoTDeviceMonitor/
├── .github/workflows/
│   └── dotnet-ci.yml                      # CI workflow: builds solution & runs 57 xUnit tests
├── docs/
│   ├── ARCHITECTURE.md                    # Architecture, OOP, validation & storage safety docs
│   ├── images/                            # Curated application & test screenshots
│   └── uml/                               # Class & Sequence diagrams (.mmd, .svg, .png)
├── IoTDeviceManager/
│   ├── NexaIoT.csproj                     # .NET 10 console application
│   ├── Program.cs                         # Composition Root (DI setup & startup load)
│   ├── Interfaces/                        # IDeviceRegistry, IDeviceStorage, IActivityLogger, IDeviceReportService, IReportExporter
│   ├── Models/                            # MonitoredDevice (abstract), NetworkDevice, ConnectionState, DeviceSummaryReport
│   ├── Services/                          # DeviceRegistry, DeviceReportService, IpAddressValidator
│   ├── Infrastructure/                    # JsonDeviceStorage, TxtActivityLogger, TxtReportExporter
│   └── Presentation/                      # ConsoleMenu
├── NexaIoT.Tests/
│   ├── NexaIoT.Tests.csproj               # xUnit test project (57 tests across 8 test files)
│   ├── ActivityLoggerTests.cs
│   ├── DeviceRegistryTests.cs
│   ├── DeviceReportServiceTests.cs
│   ├── IpAddressValidatorTests.cs
│   ├── JsonDeviceStorageTests.cs
│   ├── ReportExportTests.cs
│   ├── SortingTests.cs
│   └── StorageSafetyTests.cs
├── SampleData/
│   ├── devices.json                         # Demonstration device registry snapshot
│   ├── activity.txt                         # Demonstration activity log
│   └── health-report-20270101-162836-648.txt # Demonstration exported health report
├── IoTDeviceManager.sln
├── IoTDeviceManager.slnx
└── README.md
```

---

## Build, Run, and Test

### Visual Studio 2026
1. Open `IoTDeviceManager.slnx` (or `IoTDeviceManager.sln`).
2. Set **NexaIoT** as the startup project and press **Ctrl+F5** to run.
3. Open **Test Explorer** to run all 57 xUnit tests.

### .NET CLI
```powershell
dotnet build IoTDeviceManager.slnx
dotnet run --project IoTDeviceManager/NexaIoT.csproj
dotnet test IoTDeviceManager.slnx
```

**Latest Verified Test Result:** `57 passed, 0 failed, 0 skipped` (Total: 57).

---

## Data Storage Locations

Runtime data is stored in `%LocalAppData%\NexaIoT\` so it persists across runs without cluttering the repository:

- **Devices (JSON):** `%LocalAppData%\NexaIoT\devices.json`
- **Activity Log (TXT):** `%LocalAppData%\NexaIoT\activity.txt`
- **Exported Reports (TXT):** `%LocalAppData%\NexaIoT\reports\health-report-*.txt`

### Sample Data (`SampleData/`)

The `SampleData/` folder contains static demonstration files for assignment review and submission:

- [SampleData/devices.json](SampleData/devices.json)
- [SampleData/activity.txt](SampleData/activity.txt)
- [SampleData/health-report-20270101-162836-648.txt](SampleData/health-report-20270101-162836-648.txt)

These files are separate from the application's live runtime data under `%LocalAppData%\NexaIoT\` (and unit tests use isolated temporary folders under `Path.GetTempPath()`).
