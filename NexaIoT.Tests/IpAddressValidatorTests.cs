using NexaIoT.Models;
using NexaIoT.Services;

namespace NexaIoT.Tests
{
    public class IpAddressValidatorTests
    {
        [Theory]
        [InlineData("192.168.1.10")]
        [InlineData("0.0.0.0")]
        [InlineData("255.255.255.255")]
        [InlineData("::1")]
        [InlineData("2001:db8::1")]
        public void IsValid_CompleteAddress_ReturnsTrue(string address)
        {
            Assert.True(IpAddressValidator.IsValid(address));
        }

        [Theory]
        [InlineData("5")]
        [InlineData("192.168.1")]
        [InlineData("192.168.1.256")]
        [InlineData("192.168.01.1")]
        [InlineData("192.168.1.1.1")]
        [InlineData("192.168..1")]
        [InlineData("0x1.2.3.4")]
        [InlineData("abc")]
        [InlineData("[::1]:80")]
        [InlineData("fe80::1%hello world")]
        [InlineData("fe80::1%eth0")]
        [InlineData(" 192.168.1.10")]
        [InlineData("")]
        public void IsValid_IncompleteOrMalformedAddress_ReturnsFalse(string address)
        {
            Assert.False(IpAddressValidator.IsValid(address));
        }

        [Fact]
        public void RegisterDevice_InvalidIpAddress_ThrowsAndAddsNothing()
        {
            DeviceRegistry registry = new();

            Assert.Throws<ArgumentException>(() =>
                registry.RegisterDevice(new NetworkDevice("DEV-001", "Sensor", "192.168.1")));

            Assert.Empty(registry.GetRegisteredDevices());
        }
    }
}
