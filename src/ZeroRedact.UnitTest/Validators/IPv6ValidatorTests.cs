using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class IPv6ValidatorTests
    {
        public static IEnumerable<object[]> ValidIPv6Addresses()
        {
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334" };
            yield return new object[] { "fe80::1ff:fe23:4567:890a" };
            yield return new object[] { "::1" };
            yield return new object[] { "2001:db8::2:1" };
            yield return new object[] { "2001:DB8::2:1" };
            yield return new object[] { "::" };
            yield return new object[] { "2001:db8::" };
            yield return new object[] { "::ffff:192.168.1.1" };
            yield return new object[] { "0:0:0:0:0:ffff:192.168.1.1" };
            yield return new object[] { "fe80::1%eth0" };
            yield return new object[] { "fe80::1%eth0.100" };
            yield return new object[] { "fe80::1%12" };
            yield return new object[] { "[2001:db8::1]" };
            yield return new object[] { "[2001:db8::1]:8080" };
            yield return new object[] { "[fe80::1%12]:8080" };
            yield return new object[] { "[::ffff:192.168.1.1]:8080" };
        }

        public static IEnumerable<object[]> InvalidIPv6Addresses()
        {
            yield return new object[] { ":1" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334/64" };
            yield return new object[] { "" };
            yield return new object[] { "12:30:45" };
            yield return new object[] { "00:1A:2B:3C:4D:5E" };
            yield return new object[] { "2001:db8::12345" };
            yield return new object[] { "2001:db8::zzzz" };
            yield return new object[] { "2001:db8::١" };
            yield return new object[] { " 2001:db8::1" };
            yield return new object[] { "::John Smith" };
            yield return new object[] { "::ffff:192.168.1" };
            yield return new object[] { "::ffff:192.168.1.1111" };
            yield return new object[] { "::192.168.1.1:8080" };
            yield return new object[] { "192.168.1.1::" };
            yield return new object[] { "fe80::1%" };
            yield return new object[] { "fe80::1%eth0 John" };
            yield return new object[] { "[2001:db8::1" };
            yield return new object[] { "2001:db8::1]" };
            yield return new object[] { "[2001:db8::1]8080" };
            yield return new object[] { "[2001:db8::1]:" };
            yield return new object[] { "[2001:db8::1]:123456" };
            yield return new object[] { "[2001:db8::1]:8080]" };
        }

        [TestMethod]
        [DynamicData(nameof(ValidIPv6Addresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidIPv6Addresses(string input)
        {
            bool result = IPv6Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidIPv6Addresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidIPv6Addresses(string input)
        {
            bool result = IPv6Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
