namespace ZeroRedact.UnitTest.Options
{
    [TestClass]
    public class CustomRedactionCharacterTests
    {
        private readonly Redactor _redactor = new();

        [TestMethod]
        public void CreditCard_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<CreditCardRedaction>((type, character) =>
                _redactor.RedactCreditCard("4111 1111 1111 1111", new CreditCardRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void Date_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<DateRedaction>((type, character) =>
                _redactor.RedactDate(new DateOnly(2023, 6, 15), new DateRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void EmailAddress_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<EmailAddressRedaction>((type, character) =>
                _redactor.RedactEmailAddress("email@example.com", new EmailAddressRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void IPv4Address_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<IPv4AddressRedaction>((type, character) =>
                _redactor.RedactIPv4Address("192.0.2.146", new IPv4AddressRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void IPv6Address_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<IPv6AddressRedaction>((type, character) =>
                _redactor.RedactIPv6Address("2001:db8::2:1", new IPv6AddressRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void MACAddress_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<MACAddressRedaction>((type, character) =>
                _redactor.RedactMACAddress("00:1A:2B:3C:4D:5E", new MACAddressRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void PhoneNumber_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<PhoneNumberRedaction>((type, character) =>
                _redactor.RedactPhoneNumber("+1 (555) 123-4567", new PhoneNumberRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        [TestMethod]
        public void String_EveryRedaction_ShouldUseCustomCharacter()
            => AssertEveryRedactionUsesCustomCharacter<StringRedaction>((type, character) =>
                _redactor.RedactString("Hello, World!", new StringRedactorOptions { RedactorType = type, RedactionCharacter = character }));

        private static void AssertEveryRedactionUsesCustomCharacter<TRedaction>(Func<TRedaction, char, string> redact)
            where TRedaction : struct, Enum
        {
            foreach (var type in Enum.GetValues<TRedaction>())
            {
                // Arrange
                var defaultResult = redact(type, '*');

                // Act
                var result = redact(type, 'X');

                // Assert
                StringAssert.Contains(defaultResult, "*", type.ToString());
                Assert.AreEqual(defaultResult.Replace('*', 'X'), result, type.ToString());
            }
        }
    }
}
