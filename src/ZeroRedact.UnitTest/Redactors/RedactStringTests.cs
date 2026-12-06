using static ZeroRedact.StringRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactStringTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<StringRedaction>[] Valid =
        [
            new("a")
            {
                { All, "*" },
                { FixedLength, "********" },
                { FirstHalf, "*" },
                { SecondHalf, "*" },
                { IgnoreSymbols, "*" },
                { ShowFirstAndLast, "a" },
            },
            new("ab")
            {
                { All, "**" },
                { FixedLength, "********" },
                { FirstHalf, "*b" },
                { SecondHalf, "a*" },
                { IgnoreSymbols, "**" },
                { ShowFirstAndLast, "ab" },
            },
            new("abcdefghi")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { FirstHalf, "*****fghi" },
                { SecondHalf, "abcd*****" },
                { IgnoreSymbols, "*********" },
                { ShowFirstAndLast, "a*******i" },
            },
            new("abc123 !@#")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { FirstHalf, "*****3 !@#" },
                { SecondHalf, "abc12*****" },
                { IgnoreSymbols, "****** !@#" },
                { ShowFirstAndLast, "a********#" },
            },
            new(new string('a', 10_000))
            {
                { All, new string('*', 10_000) },
                { FixedLength, "********" },
                { FirstHalf, new string('*', 5_000) + new string('a', 5_000) },
                { SecondHalf, new string('a', 5_000) + new string('*', 5_000) },
                { IgnoreSymbols, new string('*', 10_000) },
                { ShowFirstAndLast, "a" + new string('*', 9_998) + "a" },
            },
            new("4111 1111 1111 1111")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { FirstHalf, "**********1111 1111" },
                { SecondHalf, "4111 1111**********" },
                { IgnoreSymbols, "**** **** **** ****" },
                { ShowFirstAndLast, "4*****************1" },
            },
            new("2023/06/15")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { FirstHalf, "*****06/15" },
                { SecondHalf, "2023/*****" },
                { IgnoreSymbols, "****/**/**" },
                { ShowFirstAndLast, "2********5" },
            },
            new("email@example.com")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { FirstHalf, "*********mple.com" },
                { SecondHalf, "email@ex*********" },
                { IgnoreSymbols, "*****@*******.***" },
                { ShowFirstAndLast, "e***************m" },
            },
            new("100.100.100.100")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { FirstHalf, "********100.100" },
                { SecondHalf, "100.100********" },
                { IgnoreSymbols, "***.***.***.***" },
                { ShowFirstAndLast, "1*************0" },
            },
            new("2001:0db8:85a3:0000:0000:8a2e:0370:7334")
            {
                { All, "***************************************" },
                { FixedLength, "********" },
                { FirstHalf, "********************0000:8a2e:0370:7334" },
                { SecondHalf, "2001:0db8:85a3:0000********************" },
                { IgnoreSymbols, "****:****:****:****:****:****:****:****" },
                { ShowFirstAndLast, "2*************************************4" },
            },
            new("00:1A:2B:FF:FE:3C:4D:5E")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { FirstHalf, "************FE:3C:4D:5E" },
                { SecondHalf, "00:1A:2B:FF************" },
                { IgnoreSymbols, "**:**:**:**:**:**:**:**" },
                { ShowFirstAndLast, "0*********************E" },
            },
            new("+1 (555) 123-4567")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { FirstHalf, "*********123-4567" },
                { SecondHalf, "+1 (555)*********" },
                { IgnoreSymbols, "+* (***) ***-****" },
                { ShowFirstAndLast, "+***************7" },
            },
        ];

        private static readonly string[] Invalid = [];

        public static IEnumerable<(StringRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactString_ShouldReturnExpected(StringRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new StringRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactString(input!, options));
            Assert.AreEqual(expected, _redactor.RedactString(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
