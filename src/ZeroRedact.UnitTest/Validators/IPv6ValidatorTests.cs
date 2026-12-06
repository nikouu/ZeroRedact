using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class IPv6ValidatorTests
    {
        public static string[] ValidIPv6Addresses =>
        [
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "fe80::1ff:fe23:4567:890a",
            "::1",
            "2001:db8::2:1",
            "2001:DB8::2:1",
            "::",
            "2001:db8::",
            "::ffff:192.168.1.1",
            "0:0:0:0:0:ffff:192.168.1.1",
            "fe80::1%eth0",
            "fe80::1%eth0.100",
            "fe80::1%12",
            "[2001:db8::1]",
            "[2001:db8::1]:8080",
            "[fe80::1%12]:8080",
            "[::ffff:192.168.1.1]:8080",
        ];

        public static string[] InvalidIPv6Addresses =>
        [
            ":1",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334/64",
            "",
            "12:30:45",
            "00:1A:2B:3C:4D:5E",
            "2001:db8::12345",
            "2001:db8::zzzz",
            "2001:db8::١",
            " 2001:db8::1",
            "::John Smith",
            "::ffff:192.168.1",
            "::ffff:192.168.1.1111",
            "::192.168.1.1:8080",
            "192.168.1.1::",
            "fe80::1%",
            "fe80::1%eth0 John",
            "[2001:db8::1",
            "2001:db8::1]",
            "[2001:db8::1]8080",
            "[2001:db8::1]:",
            "[2001:db8::1]:123456",
            "[2001:db8::1]:8080]",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidIPv6Addresses))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidIPv6Addresses(string input)
        {
            bool result = IPv6Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidIPv6Addresses))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidIPv6Addresses(string input)
        {
            bool result = IPv6Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
