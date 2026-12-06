using static ZeroRedact.IPv4AddressRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactIPv4AddressTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<IPv4AddressRedaction>[] Valid =
        [
            new("1.1.1.1")
            {
                { All, "*******" },
                { FixedLength, "********" },
                { Full, "*.*.*.*" },
                { ShowLastOctet, "*.*.*.1" },
            },
            new("1.1.1.10")
            {
                { All, "********" },
                { FixedLength, "********" },
                { Full, "*.*.*.**" },
                { ShowLastOctet, "*.*.*.10" },
            },
            new("1.1.1.100")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.*.*.***" },
                { ShowLastOctet, "*.*.*.100" },
            },
            new("1.1.10.1")
            {
                { All, "********" },
                { FixedLength, "********" },
                { Full, "*.*.**.*" },
                { ShowLastOctet, "*.*.**.1" },
            },
            new("1.1.10.10")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.*.**.**" },
                { ShowLastOctet, "*.*.**.10" },
            },
            new("1.1.10.100")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.*.**.***" },
                { ShowLastOctet, "*.*.**.100" },
            },
            new("1.1.100.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.*.***.*" },
                { ShowLastOctet, "*.*.***.1" },
            },
            new("1.1.100.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.*.***.**" },
                { ShowLastOctet, "*.*.***.10" },
            },
            new("1.1.100.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.*.***.***" },
                { ShowLastOctet, "*.*.***.100" },
            },
            new("1.10.1.1")
            {
                { All, "********" },
                { FixedLength, "********" },
                { Full, "*.**.*.*" },
                { ShowLastOctet, "*.**.*.1" },
            },
            new("1.10.1.10")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.**.*.**" },
                { ShowLastOctet, "*.**.*.10" },
            },
            new("1.10.1.100")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.**.*.***" },
                { ShowLastOctet, "*.**.*.100" },
            },
            new("1.10.10.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.**.**.*" },
                { ShowLastOctet, "*.**.**.1" },
            },
            new("1.10.10.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.**.**.**" },
                { ShowLastOctet, "*.**.**.10" },
            },
            new("1.10.10.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.**.**.***" },
                { ShowLastOctet, "*.**.**.100" },
            },
            new("1.10.100.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.**.***.*" },
                { ShowLastOctet, "*.**.***.1" },
            },
            new("1.10.100.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.**.***.**" },
                { ShowLastOctet, "*.**.***.10" },
            },
            new("1.10.100.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "*.**.***.***" },
                { ShowLastOctet, "*.**.***.100" },
            },
            new("1.100.1.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "*.***.*.*" },
                { ShowLastOctet, "*.***.*.1" },
            },
            new("1.100.1.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.***.*.**" },
                { ShowLastOctet, "*.***.*.10" },
            },
            new("1.100.1.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.***.*.***" },
                { ShowLastOctet, "*.***.*.100" },
            },
            new("1.100.10.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "*.***.**.*" },
                { ShowLastOctet, "*.***.**.1" },
            },
            new("1.100.10.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.***.**.**" },
                { ShowLastOctet, "*.***.**.10" },
            },
            new("1.100.10.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "*.***.**.***" },
                { ShowLastOctet, "*.***.**.100" },
            },
            new("1.100.100.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "*.***.***.*" },
                { ShowLastOctet, "*.***.***.1" },
            },
            new("1.100.100.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "*.***.***.**" },
                { ShowLastOctet, "*.***.***.10" },
            },
            new("1.100.100.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "*.***.***.***" },
                { ShowLastOctet, "*.***.***.100" },
            },
            new("10.1.1.1")
            {
                { All, "********" },
                { FixedLength, "********" },
                { Full, "**.*.*.*" },
                { ShowLastOctet, "**.*.*.1" },
            },
            new("10.1.1.10")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "**.*.*.**" },
                { ShowLastOctet, "**.*.*.10" },
            },
            new("10.1.1.100")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.*.*.***" },
                { ShowLastOctet, "**.*.*.100" },
            },
            new("10.1.10.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "**.*.**.*" },
                { ShowLastOctet, "**.*.**.1" },
            },
            new("10.1.10.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.*.**.**" },
                { ShowLastOctet, "**.*.**.10" },
            },
            new("10.1.10.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.*.**.***" },
                { ShowLastOctet, "**.*.**.100" },
            },
            new("10.1.100.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.*.***.*" },
                { ShowLastOctet, "**.*.***.1" },
            },
            new("10.1.100.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.*.***.**" },
                { ShowLastOctet, "**.*.***.10" },
            },
            new("10.1.100.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.*.***.***" },
                { ShowLastOctet, "**.*.***.100" },
            },
            new("10.10.1.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "**.**.*.*" },
                { ShowLastOctet, "**.**.*.1" },
            },
            new("10.10.1.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.**.*.**" },
                { ShowLastOctet, "**.**.*.10" },
            },
            new("10.10.1.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.**.*.***" },
                { ShowLastOctet, "**.**.*.100" },
            },
            new("10.10.10.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.**.**.*" },
                { ShowLastOctet, "**.**.**.1" },
            },
            new("10.10.10.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.**.**.**" },
                { ShowLastOctet, "**.**.**.10" },
            },
            new("10.10.10.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.**.**.***" },
                { ShowLastOctet, "**.**.**.100" },
            },
            new("10.10.100.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.**.***.*" },
                { ShowLastOctet, "**.**.***.1" },
            },
            new("10.10.100.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.**.***.**" },
                { ShowLastOctet, "**.**.***.10" },
            },
            new("10.10.100.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "**.**.***.***" },
                { ShowLastOctet, "**.**.***.100" },
            },
            new("10.100.1.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "**.***.*.*" },
                { ShowLastOctet, "**.***.*.1" },
            },
            new("10.100.1.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.***.*.**" },
                { ShowLastOctet, "**.***.*.10" },
            },
            new("10.100.1.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.***.*.***" },
                { ShowLastOctet, "**.***.*.100" },
            },
            new("10.100.10.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "**.***.**.*" },
                { ShowLastOctet, "**.***.**.1" },
            },
            new("10.100.10.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.***.**.**" },
                { ShowLastOctet, "**.***.**.10" },
            },
            new("10.100.10.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "**.***.**.***" },
                { ShowLastOctet, "**.***.**.100" },
            },
            new("10.100.100.1")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "**.***.***.*" },
                { ShowLastOctet, "**.***.***.1" },
            },
            new("10.100.100.10")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "**.***.***.**" },
                { ShowLastOctet, "**.***.***.10" },
            },
            new("10.100.100.100")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "**.***.***.***" },
                { ShowLastOctet, "**.***.***.100" },
            },
            new("100.1.1.1")
            {
                { All, "*********" },
                { FixedLength, "********" },
                { Full, "***.*.*.*" },
                { ShowLastOctet, "***.*.*.1" },
            },
            new("100.1.1.10")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "***.*.*.**" },
                { ShowLastOctet, "***.*.*.10" },
            },
            new("100.1.1.100")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.*.*.***" },
                { ShowLastOctet, "***.*.*.100" },
            },
            new("100.1.10.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "***.*.**.*" },
                { ShowLastOctet, "***.*.**.1" },
            },
            new("100.1.10.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.*.**.**" },
                { ShowLastOctet, "***.*.**.10" },
            },
            new("100.1.10.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.*.**.***" },
                { ShowLastOctet, "***.*.**.100" },
            },
            new("100.1.100.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.*.***.*" },
                { ShowLastOctet, "***.*.***.1" },
            },
            new("100.1.100.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.*.***.**" },
                { ShowLastOctet, "***.*.***.10" },
            },
            new("100.1.100.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.*.***.***" },
                { ShowLastOctet, "***.*.***.100" },
            },
            new("100.10.1.1")
            {
                { All, "**********" },
                { FixedLength, "********" },
                { Full, "***.**.*.*" },
                { ShowLastOctet, "***.**.*.1" },
            },
            new("100.10.1.10")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.**.*.**" },
                { ShowLastOctet, "***.**.*.10" },
            },
            new("100.10.1.100")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.**.*.***" },
                { ShowLastOctet, "***.**.*.100" },
            },
            new("100.10.10.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.**.**.*" },
                { ShowLastOctet, "***.**.**.1" },
            },
            new("100.10.10.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.**.**.**" },
                { ShowLastOctet, "***.**.**.10" },
            },
            new("100.10.10.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.**.**.***" },
                { ShowLastOctet, "***.**.**.100" },
            },
            new("100.10.100.1")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.**.***.*" },
                { ShowLastOctet, "***.**.***.1" },
            },
            new("100.10.100.10")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.**.***.**" },
                { ShowLastOctet, "***.**.***.10" },
            },
            new("100.10.100.100")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "***.**.***.***" },
                { ShowLastOctet, "***.**.***.100" },
            },
            new("100.100.1.1")
            {
                { All, "***********" },
                { FixedLength, "********" },
                { Full, "***.***.*.*" },
                { ShowLastOctet, "***.***.*.1" },
            },
            new("100.100.1.10")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.***.*.**" },
                { ShowLastOctet, "***.***.*.10" },
            },
            new("100.100.1.100")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.***.*.***" },
                { ShowLastOctet, "***.***.*.100" },
            },
            new("100.100.10.1")
            {
                { All, "************" },
                { FixedLength, "********" },
                { Full, "***.***.**.*" },
                { ShowLastOctet, "***.***.**.1" },
            },
            new("100.100.10.10")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.***.**.**" },
                { ShowLastOctet, "***.***.**.10" },
            },
            new("100.100.10.100")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "***.***.**.***" },
                { ShowLastOctet, "***.***.**.100" },
            },
            new("100.100.100.1")
            {
                { All, "*************" },
                { FixedLength, "********" },
                { Full, "***.***.***.*" },
                { ShowLastOctet, "***.***.***.1" },
            },
            new("100.100.100.10")
            {
                { All, "**************" },
                { FixedLength, "********" },
                { Full, "***.***.***.**" },
                { ShowLastOctet, "***.***.***.10" },
            },
            new("100.100.100.100")
            {
                { All, "***************" },
                { FixedLength, "********" },
                { Full, "***.***.***.***" },
                { ShowLastOctet, "***.***.***.100" },
            },
            new("192.168.1.1:8080")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "***.***.*.*:****" },
                { ShowLastOctet, "***.***.*.1:8080" },
            },
        ];

        private static readonly string[] Invalid =
        [
            "0",
            "0.0",
            "0.0.0",
            "0.0.0.0.0",
            "0.0.0.0/24",
            "4111 1111 1111 1111",
            "2023/06/15",
            "email@example.com",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "00:1A:2B:FF:FE:3C:4D:5E",
            "+1 (555) 123-4567",
            "abc123 !@#",
            "isla.smith.example.com",
            "192.168.1.1 John Smith",
        ];

        public static IEnumerable<(IPv4AddressRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactIPv4Address_ShouldReturnExpected(IPv4AddressRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new IPv4AddressRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactIPv4Address(input!, options));
            Assert.AreEqual(expected, _redactor.RedactIPv4Address(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
