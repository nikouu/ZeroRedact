using static ZeroRedact.PhoneNumberRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactPhoneNumberTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<PhoneNumberRedaction>[] Valid =
        [
            new("+15551234567")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "+***********" },
                { ShowLastFour, "+*******4567" },
            },
            new("+441632960961")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "+************" },
                { ShowLastFour, "+********0961" },
            },
            new("+8613712345678")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "+*************" },
                { ShowLastFour, "+*********5678" },
            },
            new("+1 (555) 123-4567")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "+* (***) ***-****" },
                { ShowLastFour, "+* (***) ***-4567" },
            },
            new("+1 555 123 4567")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+* *** *** ****" },
                { ShowLastFour, "+* *** *** 4567" },
            },
            new("+1-555-123-4567")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+*-***-***-****" },
                { ShowLastFour, "+*-***-***-4567" },
            },
            new("+44 1632 960961")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+** **** ******" },
                { ShowLastFour, "+** **** **0961" },
            },
            new("+44-1632-960961")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+**-****-******" },
                { ShowLastFour, "+**-****-**0961" },
            },
            new("+86 137 1234 5678")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "+** *** **** ****" },
                { ShowLastFour, "+** *** **** 5678" },
            },
            new("+81-3-1234-5678")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+**-*-****-****" },
                { ShowLastFour, "+**-*-****-5678" },
            },
            new("5551234567")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**********" },
                { ShowLastFour, "******4567" },
            },
            new("(555) 123-4567")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "(***) ***-****" },
                { ShowLastFour, "(***) ***-4567" },
            },
            new("555-123-4567")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***-***-****" },
                { ShowLastFour, "***-***-4567" },
            },
            new("555.123.4567")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.***.****" },
                { ShowLastFour, "***.***.4567" },
            },
            new("555 123 4567")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "*** *** ****" },
                { ShowLastFour, "*** *** 4567" },
            },
            new("555123456")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*********" },
                { ShowLastFour, "*****3456" },
            },
            new("555 123 456")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*** *** ***" },
                { ShowLastFour, "*** **3 456" },
            },
            new("(555) 123-456")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "(***) ***-***" },
                { ShowLastFour, "(***) **3-456" },
            },
            new("555-123-456")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***-***-***" },
                { ShowLastFour, "***-**3-456" },
            },
            new("555.123.456")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.***.***" },
                { ShowLastFour, "***.**3.456" },
            },
            new("+33 1 23 45 67 89")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "+** * ** ** ** **" },
                { ShowLastFour, "+** * ** ** 67 89" },
            },
            new("+49 30 123456")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "+** ** ******" },
                { ShowLastFour, "+** ** **3456" },
            },
            new("+91-9876543210")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "+**-**********" },
                { ShowLastFour, "+**-******3210" },
            },
            new("+81-90-1234-5678")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "+**-**-****-****" },
                { ShowLastFour, "+**-**-****-5678" },
            },
            new("+61 2 1234 5678")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+** * **** ****" },
                { ShowLastFour, "+** * **** 5678" },
            },
            new("+55 11 91234-5678")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "+** ** *****-****" },
                { ShowLastFour, "+** ** *****-5678" },
            },
            new("+27 21 123 4567")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "+** ** *** ****" },
                { ShowLastFour, "+** ** *** 4567" },
            },
            new("+34 612 34 56 78")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "+** *** ** ** **" },
                { ShowLastFour, "+** *** ** 56 78" },
            },
            new("+39 06 1234 5678")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "+** ** **** ****" },
                { ShowLastFour, "+** ** **** 5678" },
            },
            new("+7 495 123-45-67")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "+* *** ***-**-**" },
                { ShowLastFour, "+* *** ***-45-67" },
            },
            new("4111 1111 1111 1111")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "**** **** **** ****" },
                { ShowLastFour, "**** **** **** 1111" },
            },
            new("2023/06/15")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "****/**/**" },
                { ShowLastFour, "****/06/15" },
            },
            new("100.100.100.100")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "***.***.***.***" },
                { ShowLastFour, "***.***.**0.100" },
            },
            new("911")
            {
                { All, "***" },
                { FixedLength, "********" },
                { Full, "***" },
                { ShowLastFour, "***" },
            },
            new("12")
            {
                { All, "**" },
                { FixedLength, "********" },
                { Full, "**" },
                { ShowLastFour, "**" },
            },
            new("1-2")
            {
                { All, "***" },
                { FixedLength, "********" },
                { Full, "*-*" },
                { ShowLastFour, "*-*" },
            },
            new("5")
            {
                { All, "*" },
                { FixedLength, "********" },
                { Full, "*" },
                { ShowLastFour, "*" },
            },
            new("1 2 3")
            {
                { All, "*****" },
                { FixedLength, "********" },
                { Full, "* * *" },
                { ShowLastFour, "* * *" },
            },
            new("(555)")
            {
                { All, "*****" },
                { FixedLength, "********" },
                { Full, "(***)" },
                { ShowLastFour, "(***)" },
            },
            new("1234")
            {
                { All, "****" },
                { FixedLength, "********" },
                { Full, "****" },
                { ShowLastFour, "1234" },
            },
            new("12 34")
            {
                { All, "*****" },
                { FixedLength, "********" },
                { Full, "** **" },
                { ShowLastFour, "12 34" },
            },
        ];

        private static readonly string[] Invalid =
        [
            "15551hello234567",
            "email@example.com",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "00:1A:2B:FF:FE:3C:4D:5E",
            "abc123 !@#",
            "\u0660\u0662\u0661 \u0665\u0665\u0665 \u0661\u0662\u0663\u0664",
            "\U0001D7CE\U0001D7D0\U0001D7CF \U0001D7D3\U0001D7D3\U0001D7D3 \U0001D7CF\U0001D7D0\U0001D7D1\U0001D7D2",
            "\u24EA\u2461\u2460 \u2464\u2464\u2464 \u2460\u2461\u2462\u2463",
        ];

        public static IEnumerable<(PhoneNumberRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactPhoneNumber_ShouldReturnExpected(PhoneNumberRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new PhoneNumberRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactPhoneNumber(input!, options));
            Assert.AreEqual(expected, _redactor.RedactPhoneNumber(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
