using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class MACAddressValidatorTests
    {
        public static IEnumerable<object[]> ValidMACAddresses()
        {
            yield return new object[] { "00:1A:2B:3C:4D:5E" };
            yield return new object[] { "00-1A-2B-3C-4D-5E" };
            yield return new object[] { "00:1A:2B:3C:4D:5E:6F:70" };
            yield return new object[] { "00-1A-2B-3C-4D-5E-6F-70" };
            yield return new object[] { "00:1a:2b:3c:4d:5e" };
            yield return new object[] { "0:1A:2:3C:4:5E" };
        }

        public static IEnumerable<object[]> InvalidMACAddresses()
        {
            yield return new object[] { "00:1A:2B:3C:4D" };
            yield return new object[] { "00-1A-2B-3C-4D-5E-6F" };
            yield return new object[] { "00:1A:2B:3C:4D:5E:6F:70:80" };
            yield return new object[] { "00 1A 2B 3C 4D 5G" };
            yield return new object[] { "" };
            yield return new object[] { "00:1A:2B:3C:4D:5G" };
            yield return new object[] { "00:1A:2B:3C:4D:5E " };
            yield return new object[] { "00:1A:2B:3C:4D:\u0665E" };
            yield return new object[] { "00:1A:2B:3C:4D:" };
            yield return new object[] { ":00:1A:2B:3C:4D" };
            yield return new object[] { "00::2B:3C:4D:5E" };
            yield return new object[] { "00:1A:2B:3C:4D:5E6" };
            yield return new object[] { "00:1A-2B-3C-4D-5E" };
            yield return new object[] { "00:1A-2B-3C-4D-5E-6F" };
            yield return new object[] { "MAC: 00-1A-2B-3C-4D-5E" };
            yield return new object[] { "a-b-c-d-e-John" };
            yield return new object[] { "2001:0db8:85a3:0000:0000:8a2e:0370:7334" };
        }

        [TestMethod]
        [DynamicData(nameof(ValidMACAddresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidMACAddresses(string input)
        {
            bool result = MACAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidMACAddresses), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidMACAddresses(string input)
        {
            bool result = MACAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
