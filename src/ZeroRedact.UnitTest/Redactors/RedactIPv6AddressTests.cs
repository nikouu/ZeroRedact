using static ZeroRedact.IPv6AddressRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactIPv6AddressTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<IPv6AddressRedaction>[] Valid =
        [
            new("2001:db8::2:1")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "****:***::*:*" },
                { ShowLastQuartet, "****:***::*:1" },
            },
            new("::1")
            {
                { All, "***" },
                { FixedLength, "********" },
                { Full, "::*" },
                { ShowLastQuartet, "::1" },
            },
            new("2001:0db8:85a3:0000:0000:8a2e:0370:7334")
            {
                { All, "***************************************" },
                { FixedLength, "********" },
                { Full, "****:****:****:****:****:****:****:****" },
                { ShowLastQuartet, "****:****:****:****:****:****:****:7334" },
            },
            new("::ffff:192.168.1.1")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "::****:***.***.*.*" },
                { ShowLastQuartet, "::****:***.***.*.1" },
            },
            new("64:ff9b::203.0.113.9")
            {
                { All, "********************" },
                { FixedLength, "********" },
                { Full, "**:****::***.*.***.*" },
                { ShowLastQuartet, "**:****::***.*.***.9" },
            },
            new("00:1A:2B:FF:FE:3C:4D:5E")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "**:**:**:**:**:**:**:**" },
                { ShowLastQuartet, "**:**:**:**:**:**:**:5E" },
            },
            new("2001:0db8:85a3:0000:0000:8a2e:0370:7335")
            {
                { All, "***************************************" },
                { FixedLength, "********" },
                { Full, "****:****:****:****:****:****:****:****" },
                { ShowLastQuartet, "****:****:****:****:****:****:****:7335" },
            },
            new("fe80::1%eth0")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "****::*%****" },
                { ShowLastQuartet, "****::1%****" },
            },
            new("[2001:db8::1]:8080")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "[****:***::*]:****" },
                { ShowLastQuartet, "[****:***::*]:8080" },
            },
            new("fe80::1%eth0.100")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "****::*%****.***" },
                { ShowLastQuartet, "****::1%****.***" },
            },
        ];

        private static readonly string[] Invalid =
        [
            ":1",
            "4111 1111 1111 1111",
            "2023/06/15",
            "email@example.com",
            "100.100.100.100",
            "+1 (555) 123-4567",
            "abc123 !@#",
            "::John Smith",
            "12:30:45",
        ];

        public static IEnumerable<(IPv6AddressRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactIPv6Address_ShouldReturnExpected(IPv6AddressRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new IPv6AddressRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactIPv6Address(input!, options));
            Assert.AreEqual(expected, _redactor.RedactIPv6Address(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
