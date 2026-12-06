using ZeroRedact.Validators;

namespace ZeroRedact.UnitTest.Validators
{
    [TestClass]
    public class EmailAddressValidatorTests
    {
        public static string[] ValidEmailAddresses =>
        [
            "test@example.com",
            "user.name+tag+sorting@example.com",
            "x@example.com",
            "example-indeed@strange-example.com",
        ];

        public static string[] InvalidEmailAddresses =>
        [
            "plainaddress",
            "@missingusername.com",
            "username@com",
            "username@",
            "username@.",
        ];

        [TestMethod]
        [DynamicData(nameof(ValidEmailAddresses))]
        public void IsValidForRedaction_ShouldReturnTrue_ForValidEmailAddresses(string input)
        {
            bool result = EmailAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsTrue(result);
        }

        [TestMethod]
        [DynamicData(nameof(InvalidEmailAddresses))]
        public void IsValidForRedaction_ShouldReturnFalse_ForInvalidEmailAddresses(string input)
        {
            bool result = EmailAddressValidator.IsValidForRedaction(input.AsSpan());
            Assert.IsFalse(result);
        }
    }
}
