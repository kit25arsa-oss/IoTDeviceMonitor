namespace NexaIoT.Models
{
    /// <summary>Stores the identifying information and current state of an IoT device.</summary>
    public class MonitoredDevice
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string IpAddress { get; set; }
        public ConnectionState Status { get; set; }

        public MonitoredDevice(string id, string name, string ipAddress)
        {
            Id = id;
            Name = name;
            IpAddress = ipAddress;
            Status = ConnectionState.Offline;
        }
    }
}
