# NexaIoT Architecture & Design

**NexaIoT** follows a clean, layered C# (.NET 10) architecture with constructor-based dependency injection wired in [Program.cs](../IoTDeviceManager/Program.cs) (the Composition Root).

---

## 1. Layered Structure

| Layer | Namespace | Responsibility |
| --- | --- | --- |
| **Presentation** | `NexaIoT.Presentation` | `ConsoleMenu` handles console I/O and delegates all operations through interfaces. |
| **Interfaces** | `NexaIoT.Interfaces` | `IDeviceRegistry`, `IDeviceStorage`, `IActivityLogger`, `IDeviceReportService`, and `IReportExporter` decouple components. |
| **Services** | `NexaIoT.Services` | `DeviceRegistry`, `DeviceReportService`, and `IpAddressValidator` enforce domain rules, sorting, and validation. |
| **Models** | `NexaIoT.Models` | `MonitoredDevice` (`abstract`), `NetworkDevice`, `ConnectionState`, and `DeviceSummaryReport`. |
| **Infrastructure** | `NexaIoT.Infrastructure` | `JsonDeviceStorage`, `TxtActivityLogger`, and `TxtReportExporter` handle file persistence, logging, and report export. |

---

## 2. Object-Oriented Design

- **Abstraction & Inheritance:** `MonitoredDevice` is an `abstract` base class defining `Id`, `Name`, `IpAddress`, `Status`, `abstract DeviceCategory`, and `virtual GetSummaryLine()`. `NetworkDevice` inherits from `MonitoredDevice`, adds `Protocol` (default `"TCP/IP"`) and `IsMarkedOnline()`, and overrides `DeviceCategory` and `GetSummaryLine()`.
- **Runtime Polymorphism:** `DeviceRegistry`, `DeviceReportService`, `JsonDeviceStorage`, `TxtActivityLogger`, `TxtReportExporter`, and `ConsoleMenu` operate on `MonitoredDevice` references holding `NetworkDevice` instances at runtime.
- **Encapsulation:** `DeviceRegistry` keeps its `devices` list `private` and exposes `SaveBlockedReason` with a `private set`. `DeviceSummaryReport` exposes read-only properties.

---

## 3. Storage Safety & Validation

- **Strict IP Validation (`IpAddressValidator`):** Validates complete IPv4 addresses (four octets `0–255` with no leading zeros) and IPv6 addresses, rejecting shorthand forms like `"5"` or `"192.168.1"`.
- **Safe Loading & `SaveBlockedReason`:** `JsonDeviceStorage.LoadDevicesAsync()` parses `devices.json` with `JsonDocument`, supporting both `"$type": "network"` polymorphic records and legacy records without `$type`. If loading fails (corrupted JSON, locked file, access denied, blank file, or `null` entry) or if invalid/duplicate records are skipped, `DeviceRegistry.SaveBlockedReason` remains non-null so subsequent writes cannot overwrite existing data.
- **Atomic Saving & Rollback:** `JsonDeviceStorage.SaveDevicesAsync()` writes to `devices.json.tmp` before replacing `devices.json` via `File.Move(..., overwrite: true)`. If saving fails, `DeviceRegistry` rolls back the in-memory change.
- **Non-Fatal Activity Logging:** `TxtActivityLogger` appends timestamped events to `activity.txt` **only after** JSON persistence succeeds, catching I/O errors internally so a log failure never undoes a saved device change.

---

## 4. Sorting Comparison

`DeviceRegistry` provides two case-insensitive sorting methods for educational comparison:
- **LINQ `OrderBy` (`GetDevicesSortedByName`):** $O(n \log n)$ average time using `StringComparer.OrdinalIgnoreCase`.
- **Manual Bubble Sort (`GetDevicesBubbleSortedByName`):** $O(n^2)$ time with an early-exit `swapped` flag.

---

## 5. UML Diagrams

- **Class Diagram:** [PNG](uml/01_NexaIoT_Class_Diagram.png) | [SVG](uml/01_NexaIoT_Class_Diagram.svg) | [Mermaid](uml/01_NexaIoT_Class_Diagram.mmd)
- **Sequence Diagram (Register Device):** [PNG](uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.png) | [SVG](uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.svg) | [Mermaid](uml/02_NexaIoT_Sequence_Diagram_RegisterDevice.mmd)
