using static ZeroRedact.MACAddressRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactMACAddressTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<MACAddressRedaction>[] Valid =
        [
            new("00:1A:2B:3C:4D:5E")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "**:**:**:**:**:**" },
                { ShowLastByte, "**:**:**:**:**:5E" },
            },
            new("00:1A:2B:FF:FE:3C:4D:5E")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "**:**:**:**:**:**:**:**" },
                { ShowLastByte, "**:**:**:**:**:**:**:5E" },
            },
            new("00-1A-2B-3C-4D-5E")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "**-**-**-**-**-**" },
                { ShowLastByte, "**-**-**-**-**-5E" },
            },
            new("00-1A-2B-FF-FE-3C-4D-5E")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "**-**-**-**-**-**-**-**" },
                { ShowLastByte, "**-**-**-**-**-**-**-5E" },
            },
        ];

        private static readonly string[] Invalid =
        [
            "00 1A 2B 3C 4D 5G",
            "MAC: 00-1A-2B-3C-4D-5E",
            "00:1A-2B-3C-4D-5E-6F",
            "a-b-c-d-e-John",
            "4111 1111 1111 1111",
            "2023/06/15",
            "email@example.com",
            "100.100.100.100",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "+1 (555) 123-4567",
            "abc123 !@#",
        ];

        public static IEnumerable<(MACAddressRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactMACAddress_ShouldReturnExpected(MACAddressRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new MACAddressRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactMACAddress(input!, options));
            Assert.AreEqual(expected, _redactor.RedactMACAddress(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
