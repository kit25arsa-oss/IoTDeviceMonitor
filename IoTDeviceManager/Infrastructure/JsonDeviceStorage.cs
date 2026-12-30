using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using NexaIoT.Interfaces;
using NexaIoT.Models;

namespace NexaIoT.Infrastructure
{
    /// <summary>Persists monitored devices to and from a JSON file using System.Text.Json.</summary>
    public class JsonDeviceStorage : IDeviceStorage
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public string FilePath => _filePath;

        public JsonDeviceStorage(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Storage file path cannot be empty.", nameof(filePath));

            _filePath = filePath;
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

        /// <summary>
        /// Loads devices from the JSON file. Supports both polymorphic JSON (with $type)
        /// and legacy JSON records without a $type discriminator.
        /// </summary>
        public async Task<List<MonitoredDevice>> LoadDevicesAsync()
        {
            // Only a genuinely missing file counts as "no data". Access and locking errors
            // are passed to the caller (File.Exists would report them as a missing file).
            string json;
            try
            {
                json = await File.ReadAllTextAsync(_filePath);
            }
            catch (FileNotFoundException)
            {
                return new List<MonitoredDevice>();
            }
            catch (DirectoryNotFoundException)
            {
                return new List<MonitoredDevice>();
            }

            // The app always writes at least "[]", so an existing blank file is damaged data.
            if (string.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException($"The JSON file '{_filePath}' is empty.");
            }

            try
            {
                using JsonDocument document = JsonDocument.Parse(json);
                if (document.RootElement.ValueKind != JsonValueKind.Array)
                {
                    throw new InvalidDataException($"The JSON file '{_filePath}' must contain a JSON array.");
                }

                List<MonitoredDevice> devices = new();
                foreach (JsonElement element in document.RootElement.EnumerateArray())
                {
                    if (element.ValueKind != JsonValueKind.Object)
                    {
                        throw new InvalidDataException($"The JSON file '{_filePath}' contains an invalid device entry.");
                    }

                    MonitoredDevice? device = element.TryGetProperty("$type", out _)
                        ? element.Deserialize<MonitoredDevice>(_jsonOptions)
                        : element.Deserialize<NetworkDevice>(_jsonOptions);

                    if (device is not null)
                    {
                        devices.Add(device);
                    }
                }

                return devices;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"The JSON file '{_filePath}' contains invalid JSON: {ex.Message}", ex);
            }
            catch (NotSupportedException ex)
            {
                throw new InvalidDataException($"The JSON file '{_filePath}' contains an unsupported device type: {ex.Message}", ex);
            }
        }

        /// <summary>Saves all devices to the JSON file, creating the target directory if needed.</summary>
        public async Task SaveDevicesAsync(IEnumerable<MonitoredDevice> devices)
        {
            ArgumentNullException.ThrowIfNull(devices);

            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string tempFilePath = $"{_filePath}.tmp";
            await using (FileStream stream = File.Create(tempFilePath))
            {
                await JsonSerializer.SerializeAsync(stream, devices, _jsonOptions);
            }

            File.Move(tempFilePath, _filePath, overwrite: true);
        }
    }
}
