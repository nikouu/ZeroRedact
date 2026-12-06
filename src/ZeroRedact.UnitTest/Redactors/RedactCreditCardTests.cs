using static ZeroRedact.CreditCardRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactCreditCardTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<CreditCardRedaction>[] Valid =
        [
            new("4111111111111111")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "****************" },
                { ShowLastFour, "************1111" },
                { ShowFirstSixLastFour, "411111******1111" },
            },
            new("4111 1111 1111 1111")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "**** **** **** ****" },
                { ShowLastFour, "**** **** **** 1111" },
                { ShowFirstSixLastFour, "4111 11** **** 1111" },
            },
            new("4111-1111-1111-1111")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "****-****-****-****" },
                { ShowLastFour, "****-****-****-1111" },
                { ShowFirstSixLastFour, "4111-11**-****-1111" },
            },
            new("411111111111111")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "***************" },
                { ShowLastFour, "***********1111" },
                { ShowFirstSixLastFour, "411111*****1111" },
            },
            new("4111 1111 1111 111")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "**** **** **** ***" },
                { ShowLastFour, "**** **** ***1 111" },
                { ShowFirstSixLastFour, "4111 11** ***1 111" },
            },
            new("4111-1111-1111-111")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "****-****-****-***" },
                { ShowLastFour, "****-****-***1-111" },
                { ShowFirstSixLastFour, "4111-11**-***1-111" },
            },
            new("41111111111111")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "**************" },
                { ShowLastFour, "**********1111" },
                { ShowFirstSixLastFour, "411111****1111" },
            },
            new("4111 1111 1111 11")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "**** **** **** **" },
                { ShowLastFour, "**** **** **11 11" },
                { ShowFirstSixLastFour, "4111 11** **11 11" },
            },
            new("4111-1111-1111-11")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "****-****-****-**" },
                { ShowLastFour, "****-****-**11-11" },
                { ShowFirstSixLastFour, "4111-11**-**11-11" },
            },
            new("4111111111111")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "*************" },
                { ShowLastFour, "*********1111" },
                { ShowFirstSixLastFour, "411111***1111" },
            },
            new("4111 1111 1111 1")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "**** **** **** *" },
                { ShowLastFour, "**** **** *111 1" },
                { ShowFirstSixLastFour, "4111 11** *111 1" },
            },
            new("4111-1111-1111-1")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "****-****-****-*" },
                { ShowLastFour, "****-****-*111-1" },
                { ShowFirstSixLastFour, "4111-11**-*111-1" },
            },
            new("1234 5678 9012 3456 789")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "**** **** **** **** ***" },
                { ShowLastFour, "**** **** **** ***6 789" },
                { ShowFirstSixLastFour, "1234 56** **** ***6 789" },
            },
        ];

        private static readonly string[] Invalid =
        [
            "4111 1111 1111 111X",
            "1234-5678-90",
            "2023/06/15",
            "email@example.com",
            "100.100.100.100",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "00:1A:2B:FF:FE:3C:4D:5E",
            "+1 (555) 123-4567",
            "abc123 !@#",
        ];

        public static IEnumerable<(CreditCardRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactCreditCard_ShouldReturnExpected(CreditCardRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new CreditCardRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactCreditCard(input!, options));
            Assert.AreEqual(expected, _redactor.RedactCreditCard(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
