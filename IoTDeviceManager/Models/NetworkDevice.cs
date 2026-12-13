namespace NexaIoT.Models
{
    /// <summary>Represents a network-connected IoT device with communication protocol details.</summary>
    public class NetworkDevice : MonitoredDevice
    {
        public string Protocol { get; set; }

        public override string DeviceCategory => "Network Device";

        public NetworkDevice(string id, string name, string ipAddress, string protocol = "TCP/IP")
            : base(id, name, ipAddress)
        {
            Protocol = string.IsNullOrWhiteSpace(protocol) ? "TCP/IP" : protocol;
        }

        /// <summary>Returns true when the device's recorded status is Online.</summary>
        public bool IsMarkedOnline()
        {
            return Status == ConnectionState.Online;
        }

        public override string GetSummaryLine()
        {
            return $"{base.GetSummaryLine()} [{DeviceCategory} - {Protocol}]";
        }
    }
}
