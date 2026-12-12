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
    ├── Program.cs                         # Application entry point & console demo
    ├── Interfaces/
    │   └── IDeviceRegistry.cs             # Contract for device registry operations
    ├── Models/
    │   ├── ConnectionState.cs             # Enum for device operational states
    │   └── MonitoredDevice.cs             # Model representing an IoT device
    ├── Services/
    │   └── DeviceRegistry.cs              # In-memory implementation of IDeviceRegistry
    ├── Infrastructure/                    # Reserved for future persistence/logging
    └── Presentation/                      # Reserved for future UI/presentation logic
```

### Main Types & Responsibilities

| Type | Namespace | Purpose |
| --- | --- | --- |
| `Program` | *(top-level statements)* | Entry point that creates a `DeviceRegistry`, registers sample devices, and prints registered and sorted devices to the console. |
| `MonitoredDevice` | `NexaIoT.Models` | Represents an IoT device with `Id`, `Name`, `IpAddress`, and `Status`. |
| `ConnectionState` | `NexaIoT.Models` | Enumerates the operational states of a device (`Online`, `Offline`, `Maintenance`). |
| `IDeviceRegistry` | `NexaIoT.Interfaces` | Defines the operations supported by the device registry (register, list, find by ID, change status, sort by name). |
| `DeviceRegistry` | `NexaIoT.Services` | Implements `IDeviceRegistry` using an in-memory `List<MonitoredDevice>`. |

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

- **JSON Persistence:** Saving and loading registered devices to/from a JSON file (planned for `Infrastructure/`).
- **TXT Logging:** Writing device events and status changes to a `.txt` log file.
- **Reports:** Generating summary or status reports for monitored devices.
- **Unit Testing:** Automated unit tests to verify `DeviceRegistry` and `MonitoredDevice` behaviour.
