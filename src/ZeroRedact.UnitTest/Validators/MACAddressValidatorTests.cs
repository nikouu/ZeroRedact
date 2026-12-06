using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class MACAddressValidatorTests
    {
        public static string[] ValidMACAddresses =>
        [
            "00:1A:2B:3C:4D:5E",
            "00-1A-2B-3C-4D-5E",
            "00:1A:2B:3C:4D:5E:6F:70",
            "00-1A-2B-3C-4D-5E-6F-70",
            "00:1a:2b:3c:4d:5e",
            "0:1A:2:3C:4:5E",
        ];

        public static string[] InvalidMACAddresses =>
        [
            "00:1A:2B:3C:4D",
            "00-1A-2B-3C-4D-5E-6F",
            "00:1A:2B:3C:4D:5E:6F:70:80",
            "00 1A 2B 3C 4D 5G",
            "",
            "00:1A:2B:3C:4D:5G",
            "00:1A:2B:3C:4D:5E ",
            "00:1A:2B:3C:4D:\u0665E",
            "00:1A:2B:3C:4D:",
            ":00:1A:2B:3C:4D",
            "00::2B:3C:4D:5E",
            "00:1A:2B:3C:4D:5E6",
            "00:1A-2B-3C-4D-5E",
            "00:1A-2B-3C-4D-5E-6F",
            "MAC: 00-1A-2B-3C-4D-5E",
            "a-b-c-d-e-John",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidMACAddresses))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidMACAddresses(string input)
        {
            bool result = MACAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidMACAddresses))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidMACAddresses(string input)
        {
            bool result = MACAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
