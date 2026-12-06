using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class IPv4ValidatorTests
    {
        public static string[] ValidIPv4Addresses =>
        [
            "192.168.1.1",
            "10.0.0.1",
            "172.16.0.1",
            "8.8.8.8",
            "192.168.1.1:8080",
            "192.168.1.1:65535",
        ];

        public static string[] InvalidIPv4Addresses =>
        [
            "192.168.1",
            "192.168.1.1/24",
            "192.168.1.1.1",
            "",
            "192.168.1.",
            ".168.1.1",
            "192..1.1",
            "192.168.1.1111",
            "192.168.1.١",
            " 192.168.1.1",
            "192.168.1.1 John Smith",
            "isla.smith.example.com",
            "192.168.1.1:",
            "192.168.1.1:123456",
            "192.168.1.1:http",
            "192.168.1.1:80:80",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidIPv4Addresses))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidIPv4Addresses(string input)
        {
            bool result = IPv4Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidIPv4Addresses))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidIPv4Addresses(string input)
        {
            bool result = IPv4Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
