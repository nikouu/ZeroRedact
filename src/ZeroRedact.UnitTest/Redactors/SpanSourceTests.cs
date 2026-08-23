namespace ZeroRedact.UnitTest.Redactors
{
    // Each redactor pins its input with `fixed` and then reads through a raw pointer to the
    // span's first character. What that pins, and where the pointer starts, depends on the memory behind the span.
    // The other tests only ever pass a span over a string. These pass the rest:
    // - an array (different object layout),
    // - a slice starting mid-array (the redaction must use the span's start, not the object's),
    // - and stack memory (which the GC never moves, so `fixed` has nothing to pin).
    [TestClass]
    public class SpanSourceTests
    {
        private delegate string RedactSpan(ReadOnlySpan<char> value);

        private Redactor _redactor;

        [TestInitialize]
        public void Setup()
        {
            _redactor = new Redactor();
        }

        private static void AssertSpanSourcesAgree(string input, string expected, RedactSpan redact)
        {
            Assert.AreEqual(expected, redact(input), "string");

            char[] array = input.ToCharArray();
            Assert.AreEqual(expected, redact(array), "char[] backed span");

            char[] padded = ("<<<" + input + ">>>").ToCharArray();
            Assert.AreEqual(expected, redact(padded.AsSpan(3, input.Length)), "offset slice");

            Span<char> stack = stackalloc char[input.Length];
            input.CopyTo(stack);
            Assert.AreEqual(expected, redact(stack), "stackalloc span");
        }

        [TestMethod]
        public void RedactString_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new StringRedactorOptions { RedactorType = StringRedaction.FirstHalf };

            AssertSpanSourcesAgree("Hello World", "******World", value => _redactor.RedactString(value, options));
        }

        [TestMethod]
        public void RedactEmailAddress_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new EmailAddressRedactorOptions { RedactorType = EmailAddressRedaction.Username };

            AssertSpanSourcesAgree("email@example.com", "*****@example.com", value => _redactor.RedactEmailAddress(value, options));
        }

        [TestMethod]
        public void RedactCreditCard_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new CreditCardRedactorOptions { RedactorType = CreditCardRedaction.ShowLastFour };

            AssertSpanSourcesAgree("4111111111111111", "************1111", value => _redactor.RedactCreditCard(value, options));
        }

        [TestMethod]
        public void RedactPhoneNumber_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new PhoneNumberRedactorOptions { RedactorType = PhoneNumberRedaction.ShowLastFour };

            AssertSpanSourcesAgree("+15551234567", "+*******4567", value => _redactor.RedactPhoneNumber(value, options));
        }

        [TestMethod]
        public void RedactIPv4Address_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new IPv4AddressRedactorOptions { RedactorType = IPv4AddressRedaction.ShowLastOctet };

            AssertSpanSourcesAgree("192.168.1.100", "***.***.*.100", value => _redactor.RedactIPv4Address(value, options));
        }

        [TestMethod]
        public void RedactIPv6Address_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new IPv6AddressRedactorOptions { RedactorType = IPv6AddressRedaction.ShowLastQuartet };

            AssertSpanSourcesAgree("2001:db8::2:1", "****:***::*:1", value => _redactor.RedactIPv6Address(value, options));
        }

        [TestMethod]
        public void RedactMACAddress_AllSpanSources_ShouldReturnSameRedaction()
        {
            var options = new MACAddressRedactorOptions { RedactorType = MACAddressRedaction.ShowLastByte };

            AssertSpanSourcesAgree("00:1A:2B:3C:4D:5E", "**:**:**:**:**:5E", value => _redactor.RedactMACAddress(value, options));
        }
    }
}
