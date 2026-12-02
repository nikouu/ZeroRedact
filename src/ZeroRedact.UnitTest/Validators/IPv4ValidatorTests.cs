using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class IPv4ValidatorTests
    {
        public static IEnumerable<object[]> ValidIPv4Addresses()
        {
            yield return new object[] { "192.168.1.1" };
            yield return new object[] { "10.0.0.1" };
            yield return new object[] { "172.16.0.1" };
            yield return new object[] { "8.8.8.8" };
            yield return new object[] { "192.168.1.1:8080" };
            yield return new object[] { "192.168.1.1:65535" };
        }

        public static IEnumerable<object[]> InvalidIPv4Addresses()
        {
            yield return new object[] { "192.168.1" };
            yield return new object[] { "192.168.1.1/24" };
            yield return new object[] { "192.168.1.1.1" };
            yield return new object[] { "" };
            yield return new object[] { "192.168.1." };
            yield return new object[] { ".168.1.1" };
            yield return new object[] { "192..1.1" };
            yield return new object[] { "192.168.1.1111" };
            yield return new object[] { "192.168.1.١" };
            yield return new object[] { " 192.168.1.1" };
            yield return new object[] { "192.168.1.1 John Smith" };
            yield return new object[] { "isla.smith.example.com" };
            yield return new object[] { "192.168.1.1:" };
            yield return new object[] { "192.168.1.1:123456" };
            yield return new object[] { "192.168.1.1:http" };
            yield return new object[] { "192.168.1.1:80:80" };
        }

        [TestMethod]
        [DynamicData(nameof(ValidIPv4Addresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidIPv4Addresses(string input)
        {
            bool result = IPv4Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidIPv4Addresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidIPv4Addresses(string input)
        {
            bool result = IPv4Validator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
