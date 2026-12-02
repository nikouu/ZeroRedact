using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class PhoneNumberValidatorTests
    {
        public static IEnumerable<object[]> ValidPhoneNumbers()
        {
            yield return new object[] { "15551234567" };
            yield return new object[] { "+15551234567" };
            yield return new object[] { "+1 (555) 123-4567" };
            yield return new object[] { "+81-90-1234-5678" };
        }

        public static IEnumerable<object[]> InvalidPhoneNumbers()
        {
            yield return new object[] { "A15551234567" };
            yield return new object[] { "+1-800-FLOWERS" };
            yield return new object[] { "\u0660\u0662\u0661 \u0665\u0665\u0665 \u0661\u0662\u0663\u0664" };
            yield return new object[] { "\uFF10\uFF12\uFF11 \uFF15\uFF15\uFF15 \uFF11\uFF12\uFF13\uFF14" };
            yield return new object[] { "\U0001D7CE\U0001D7D0\U0001D7CF \U0001D7D3\U0001D7D3\U0001D7D3 \U0001D7CF\U0001D7D0\U0001D7D1\U0001D7D2" };
            yield return new object[] { "021 555 123\uD835" };
            yield return new object[] { "\u24EA\u2461\u2460 \u2464\u2464\u2464 \u2460\u2461\u2462\u2463" };
            yield return new object[] { "\u2070\u00B2\u00B9 \u2075\u2075\u2075 \u00B9\u00B2\u00B3\u2074" };
            yield return new object[] { "021 555 123\u2163" };
        }

        [TestMethod]
        [DynamicData(nameof(ValidPhoneNumbers), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidPhoneNumbers(string input)
        {
            bool result = PhoneNumberValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidPhoneNumbers), DynamicDataSourceType.Method)]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidPhoneNumbers(string input)
        {
            bool result = PhoneNumberValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
