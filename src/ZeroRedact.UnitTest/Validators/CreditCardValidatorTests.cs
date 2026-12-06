using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class CreditCardValidatorTests
    {
        public static string[] ValidCreditCardNumbers =>
        [
            "4111 1111 1111 1111",
            "4111-1111-1111-1111",
            "4111 1111 1111 111",
            "4111 1111 1111 11",
        ];

        public static string[] InvalidCreditCardNumbers =>
        [
            "4111",
            "4111 1111 1111 111X",
            "4111_1111_1111_1111",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidCreditCardNumbers))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidCreditCardNumbers(string input)
        {
            bool result = CreditCardValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidCreditCardNumbers))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidCreditCardNumbers(string input)
        {
            bool result = CreditCardValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
