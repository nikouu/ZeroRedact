using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class PhoneNumberValidatorTests
    {
        public static string[] ValidPhoneNumbers =>
        [
            "15551234567",
            "+15551234567",
            "+1 (555) 123-4567",
            "+81-90-1234-5678",
        ];

        public static string[] InvalidPhoneNumbers =>
        [
            "A15551234567",
            "+1-800-FLOWERS",
            "\u0660\u0662\u0661 \u0665\u0665\u0665 \u0661\u0662\u0663\u0664",
            "\uFF10\uFF12\uFF11 \uFF15\uFF15\uFF15 \uFF11\uFF12\uFF13\uFF14",
            "\U0001D7CE\U0001D7D0\U0001D7CF \U0001D7D3\U0001D7D3\U0001D7D3 \U0001D7CF\U0001D7D0\U0001D7D1\U0001D7D2",
            "021 555 123\uD835",
            "\u24EA\u2461\u2460 \u2464\u2464\u2464 \u2460\u2461\u2462\u2463",
            "\u2070\u00B2\u00B9 \u2075\u2075\u2075 \u00B9\u00B2\u00B3\u2074",
            "021 555 123\u2163",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidPhoneNumbers))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidPhoneNumbers(string input)
        {
            bool result = PhoneNumberValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidPhoneNumbers))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidPhoneNumbers(string input)
        {
            bool result = PhoneNumberValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
