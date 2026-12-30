using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace NexaIoT.Services
{
    /// <summary>Checks that text is a complete IP address.</summary>
    public static class IpAddressValidator
    {
        /// <summary>
        /// Accepts IPv4 written as four numbers from 0 to 255 (no leading zeros), or IPv6.
        /// IPAddress.TryParse alone also accepts short forms such as "5" or "192.168.1".
        /// </summary>
        public static bool IsValid(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)
                || value.Any(char.IsWhiteSpace)
                || !IPAddress.TryParse(value, out IPAddress? address))
            {
                return false;
            }

            if (address.AddressFamily == AddressFamily.InterNetworkV6)
                return !value.StartsWith('[') && !value.Contains('%');

            string[] parts = value.Split('.');
            return parts.Length == 4 && parts.All(part =>
                byte.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out byte number)
                && number.ToString(CultureInfo.InvariantCulture) == part);
        }
    }
}
