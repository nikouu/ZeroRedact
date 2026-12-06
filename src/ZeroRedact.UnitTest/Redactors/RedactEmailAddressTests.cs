using static ZeroRedact.EmailAddressRedaction;

namespace ZeroRedact.UnitTest.Redactors
{
    [TestClass]
    public class RedactEmailAddressTests
    {
        private readonly Redactor _redactor = new();

        private static readonly Row<EmailAddressRedaction>[] Valid =
        [
            new("email@example.com")
            {
                { All, "*****************" },
                { FixedLength, "********" },
                { Full, "*****@*******.***" },
                { Username, "*****@example.com" },
                { FirstHalfUsername, "***il@example.com" },
                { Middle, "em*********le.com" },
                { MostUsername, "e***l@example.com" },
                { ShowFirstCharacters, "e****@e******.com" },
            },
            new("firstname.lastname@example.com")
            {
                { All, "******************************" },
                { FixedLength, "********" },
                { Full, "******************@*******.***" },
                { Username, "******************@example.com" },
                { FirstHalfUsername, "*********.lastname@example.com" },
                { Middle, "firstname***************le.com" },
                { MostUsername, "f****************e@example.com" },
                { ShowFirstCharacters, "f*****************@e******.com" },
            },
            new("email@subdomain.example.com")
            {
                { All, "***************************" },
                { FixedLength, "********" },
                { Full, "*****@*****************.***" },
                { Username, "*****@subdomain.example.com" },
                { FirstHalfUsername, "***il@subdomain.example.com" },
                { Middle, "em**************example.com" },
                { MostUsername, "e***l@subdomain.example.com" },
                { ShowFirstCharacters, "e****@s****************.com" },
            },
            new("firstname+lastname@example.com")
            {
                { All, "******************************" },
                { FixedLength, "********" },
                { Full, "******************@*******.***" },
                { Username, "******************@example.com" },
                { FirstHalfUsername, "*********+lastname@example.com" },
                { Middle, "firstname***************le.com" },
                { MostUsername, "f****************e@example.com" },
                { ShowFirstCharacters, "f*****************@e******.com" },
            },
            new("1234567890@example.com")
            {
                { All, "**********************" },
                { FixedLength, "********" },
                { Full, "**********@*******.***" },
                { Username, "**********@example.com" },
                { FirstHalfUsername, "*****67890@example.com" },
                { Middle, "12345***********le.com" },
                { MostUsername, "1********0@example.com" },
                { ShowFirstCharacters, "1*********@e******.com" },
            },
            new("email@example-one.com")
            {
                { All, "*********************" },
                { FixedLength, "********" },
                { Full, "*****@***********.***" },
                { Username, "*****@example-one.com" },
                { FirstHalfUsername, "***il@example-one.com" },
                { Middle, "em***********-one.com" },
                { MostUsername, "e***l@example-one.com" },
                { ShowFirstCharacters, "e****@e**********.com" },
            },
            new("_______@example.com")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "*******@*******.***" },
                { Username, "*******@example.com" },
                { FirstHalfUsername, "****___@example.com" },
                { Middle, "___**********le.com" },
                { MostUsername, "_*****_@example.com" },
                { ShowFirstCharacters, "_******@e******.com" },
            },
            new("email@example.name")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "*****@*******.****" },
                { Username, "*****@example.name" },
                { FirstHalfUsername, "***il@example.name" },
                { Middle, "em**********e.name" },
                { MostUsername, "e***l@example.name" },
                { ShowFirstCharacters, "e****@e******.name" },
            },
            new("email@example.museum")
            {
                { All, "********************" },
                { FixedLength, "********" },
                { Full, "*****@*******.******" },
                { Username, "*****@example.museum" },
                { FirstHalfUsername, "***il@example.museum" },
                { Middle, "em***********.museum" },
                { MostUsername, "e***l@example.museum" },
                { ShowFirstCharacters, "e****@e******.museum" },
            },
            new("email@example.co.jp")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "*****@**********.**" },
                { Username, "*****@example.co.jp" },
                { FirstHalfUsername, "***il@example.co.jp" },
                { Middle, "em**********e.co.jp" },
                { MostUsername, "e***l@example.co.jp" },
                { ShowFirstCharacters, "e****@e*********.jp" },
            },
            new("firstname-lastname@example.com")
            {
                { All, "******************************" },
                { FixedLength, "********" },
                { Full, "******************@*******.***" },
                { Username, "******************@example.com" },
                { FirstHalfUsername, "*********-lastname@example.com" },
                { Middle, "firstname***************le.com" },
                { MostUsername, "f****************e@example.com" },
                { ShowFirstCharacters, "f*****************@e******.com" },
            },
            new("#@%^%#$@#$@#.com")
            {
                { All, "****************" },
                { FixedLength, "********" },
                { Full, "**********@*.***" },
                { Username, "**********@#.com" },
                { FirstHalfUsername, "*****#$@#$@#.com" },
                { Middle, "#@%^%********com" },
                { MostUsername, "#********$@#.com" },
                { ShowFirstCharacters, "#*********@#.com" },
            },
            new("Joe Smith <email@example.com>")
            {
                { All, "*****************************" },
                { FixedLength, "********" },
                { Full, "****************@*******.****" },
                { Username, "****************@example.com>" },
                { FirstHalfUsername, "********h <email@example.com>" },
                { Middle, "Joe Smit***************e.com>" },
                { MostUsername, "J**************l@example.com>" },
                { ShowFirstCharacters, "J***************@e******.com>" },
            },
            new("email@example@example.com")
            {
                { All, "*************************" },
                { FixedLength, "********" },
                { Full, "*************@*******.***" },
                { Username, "*************@example.com" },
                { FirstHalfUsername, "*******xample@example.com" },
                { Middle, "email@*************le.com" },
                { MostUsername, "e***********e@example.com" },
                { ShowFirstCharacters, "e************@e******.com" },
            },
            new(".email@example.com")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "******@*******.***" },
                { Username, "******@example.com" },
                { FirstHalfUsername, "***ail@example.com" },
                { Middle, ".em*********le.com" },
                { MostUsername, ".****l@example.com" },
                { ShowFirstCharacters, ".*****@e******.com" },
            },
            new("email.@example.com")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "******@*******.***" },
                { Username, "******@example.com" },
                { FirstHalfUsername, "***il.@example.com" },
                { Middle, "ema*********le.com" },
                { MostUsername, "e****.@example.com" },
                { ShowFirstCharacters, "e*****@e******.com" },
            },
            new("email@example.com (Joe Smith)")
            {
                { All, "*****************************" },
                { FixedLength, "********" },
                { Full, "*****@*******.***************" },
                { Username, "*****@example.com (Joe Smith)" },
                { FirstHalfUsername, "***il@example.com (Joe Smith)" },
                { Middle, "em*************** (Joe Smith)" },
                { MostUsername, "e***l@example.com (Joe Smith)" },
                { ShowFirstCharacters, "e****@e******.com (Joe Smith)" },
            },
            new("email@-example.com")
            {
                { All, "******************" },
                { FixedLength, "********" },
                { Full, "*****@********.***" },
                { Username, "*****@-example.com" },
                { FirstHalfUsername, "***il@-example.com" },
                { Middle, "em**********le.com" },
                { MostUsername, "e***l@-example.com" },
                { ShowFirstCharacters, "e****@-*******.com" },
            },
            new("email@[123.123.123.123]")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "*****@************.****" },
                { Username, "*****@[123.123.123.123]" },
                { FirstHalfUsername, "***il@[123.123.123.123]" },
                { Middle, "em************.123.123]" },
                { MostUsername, "e***l@[123.123.123.123]" },
                { ShowFirstCharacters, "e****@[***********.123]" },
            },
            new("email@123.123.123.123")
            {
                { All, "*********************" },
                { FixedLength, "********" },
                { Full, "*****@***********.***" },
                { Username, "*****@123.123.123.123" },
                { FirstHalfUsername, "***il@123.123.123.123" },
                { Middle, "em***********.123.123" },
                { MostUsername, "e***l@123.123.123.123" },
                { ShowFirstCharacters, "e****@1**********.123" },
            },
            new("email@111.222.333.44444")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "*****@***********.*****" },
                { Username, "*****@111.222.333.44444" },
                { FirstHalfUsername, "***il@111.222.333.44444" },
                { Middle, "em************333.44444" },
                { MostUsername, "e***l@111.222.333.44444" },
                { ShowFirstCharacters, "e****@1**********.44444" },
            },
            new("\"email\"@example.com")
            {
                { All, "*******************" },
                { FixedLength, "********" },
                { Full, "*******@*******.***" },
                { Username, "*******@example.com" },
                { FirstHalfUsername, "****il\"@example.com" },
                { Middle, "\"em**********le.com" },
                { MostUsername, "\"*****\"@example.com" },
                { ShowFirstCharacters, "\"******@e******.com" },
            },
            new("”(),:;<>[\\]@example.com")
            {
                { All, "***********************" },
                { FixedLength, "********" },
                { Full, "***********@*******.***" },
                { Username, "***********@example.com" },
                { FirstHalfUsername, "******<>[\\]@example.com" },
                { Middle, "”(),:************le.com" },
                { MostUsername, "”*********]@example.com" },
                { ShowFirstCharacters, "”**********@e******.com" },
            },
            new("just”not”right@example.com")
            {
                { All, "**************************" },
                { FixedLength, "********" },
                { Full, "**************@*******.***" },
                { Username, "**************@example.com" },
                { FirstHalfUsername, "*******t”right@example.com" },
                { Middle, "just”no*************le.com" },
                { MostUsername, "j************t@example.com" },
                { ShowFirstCharacters, "j*************@e******.com" },
            },
            new("this\\ is\"really\"not\\allowed@example.com")
            {
                { All, "***************************************" },
                { FixedLength, "********" },
                { Full, "***************************@*******.***" },
                { Username, "***************************@example.com" },
                { FirstHalfUsername, "**************y\"not\\allowed@example.com" },
                { Middle, "this\\ is\"real********************le.com" },
                { MostUsername, "t*************************d@example.com" },
                { ShowFirstCharacters, "t**************************@e******.com" },
            },
            new("much.”more\\ unusual”@example.com")
            {
                { All, "********************************" },
                { FixedLength, "********" },
                { Full, "********************@*******.***" },
                { Username, "********************@example.com" },
                { FirstHalfUsername, "**********\\ unusual”@example.com" },
                { Middle, "much.”more****************le.com" },
                { MostUsername, "m******************”@example.com" },
                { ShowFirstCharacters, "m*******************@e******.com" },
            },
            new("very.”(),:;<>[]”.VERY.”very@\\\\ \"very”.unusual@strange.example.com")
            {
                { All, "*****************************************************************" },
                { FixedLength, "********" },
                { Full, "*********************************************@***************.***" },
                { Username, "*********************************************@strange.example.com" },
                { FirstHalfUsername, "***********************very@\\\\ \"very”.unusual@strange.example.com" },
                { Middle, "very.”(),:;<>[]”.VERY.*********************************xample.com" },
                { MostUsername, "v*******************************************l@strange.example.com" },
                { ShowFirstCharacters, "v********************************************@s**************.com" },
            },
            new("very.unusual.”@”.unusual.com@example.com")
            {
                { All, "****************************************" },
                { FixedLength, "********" },
                { Full, "****************************@*******.***" },
                { Username, "****************************@example.com" },
                { FirstHalfUsername, "**************@”.unusual.com@example.com" },
                { Middle, "very.unusual.”********************le.com" },
                { MostUsername, "v**************************m@example.com" },
                { ShowFirstCharacters, "v***************************@e******.com" },
            },
        ];

        private static readonly string[] Invalid =
        [
            "john.smith@companyname",
            "plainaddress",
            "@example.com",
            "email.example.com",
            "email..email@example.com",
            "email@example",
            "email@example..com",
            "Abc..123@example.com",
            "4111 1111 1111 1111",
            "2023/06/15",
            "100.100.100.100",
            "2001:0db8:85a3:0000:0000:8a2e:0370:7334",
            "00:1A:2B:FF:FE:3C:4D:5E",
            "+1 (555) 123-4567",
            "abc123 !@#",
        ];

        public static IEnumerable<(EmailAddressRedaction, string?, string)> Cases()
            => RedactionCases.Build(Valid, Invalid);

        [TestMethod]
        [DynamicData(nameof(Cases))]
        public void RedactEmailAddress_ShouldReturnExpected(EmailAddressRedaction mode, string? input, string expected)
        {
            var original = RedactionCases.Copy(input);
            var options = new EmailAddressRedactorOptions { RedactorType = mode };

            Assert.AreEqual(expected, _redactor.RedactEmailAddress(input!, options));
            Assert.AreEqual(expected, _redactor.RedactEmailAddress(input.AsSpan(), options).ToString());
            Assert.AreEqual(original, input);
        }
    }
}
