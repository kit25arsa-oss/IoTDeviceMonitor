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

        /// <summary>Loads devices from the JSON file. Returns an empty list if the file is missing or empty.</summary>
        public async Task<List<MonitoredDevice>> LoadDevicesAsync()
        {
            if (!File.Exists(_filePath))
            {
                return new List<MonitoredDevice>();
            }

            string json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<MonitoredDevice>();
            }

            try
            {
                List<MonitoredDevice>? devices = JsonSerializer.Deserialize<List<MonitoredDevice>>(json, _jsonOptions);
                if (devices is null)
                {
                    throw new InvalidDataException($"The JSON file '{_filePath}' deserialized to null.");
                }

                return devices;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException($"The JSON file '{_filePath}' contains invalid JSON: {ex.Message}", ex);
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
