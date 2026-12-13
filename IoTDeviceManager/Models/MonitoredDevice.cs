using System.Text.Json.Serialization;

namespace NexaIoT.Models
{
    /// <summary>Represents the abstract base class for all monitored IoT devices.</summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(NetworkDevice), "network")]
    public abstract class MonitoredDevice
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public ConnectionState Status { get; set; }

        public abstract string DeviceCategory { get; }

        protected MonitoredDevice(string id, string name, string ipAddress)
        {
            Id = id;
            Name = name;
            IpAddress = ipAddress;
            Status = ConnectionState.Offline;
        }

        /// <summary>Returns a formatted single-line summary of the device.</summary>
        public virtual string GetSummaryLine()
        {
            return $"{Id,-10} {Name,-24} {IpAddress,-16} {Status}";
        }
    }
}
