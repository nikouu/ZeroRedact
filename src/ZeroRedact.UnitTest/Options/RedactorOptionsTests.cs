using System.Globalization;

namespace ZeroRedact.UnitTest.Options
{
    [TestClass]
    public class RedactorOptionsTests
    {
        // Each level sets different values, so the output shows which level was used.
        private const char TopCharacter = 'A';
        private const int TopLength = 3;
        private const char TypeCharacter = 'B';
        private const int TypeLength = 5;
        private const char CallCharacter = 'C';
        private const int CallLength = 7;

        private static readonly string[] TopSettings = ["none", "character", "length", "both"];
        private static readonly string[] TypeSettings = [.. TopSettings, "fixed length", "fixed length, character", "fixed length, length", "fixed length, both"];
        private static readonly string[] CallSettings = ["no options", "empty options", "fixed length", "fixed length, character", "fixed length, length", "fixed length, both"];

        private static readonly IOptionsType[] Types =
        [
            new OptionsType<CreditCardRedactorOptions, CreditCardRedaction>(
                "CreditCard", "****-****-****-****", CreditCardRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { CreditCardRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactCreditCard("4111-1111-1111-1111", o) : redactor.RedactCreditCard("4111-1111-1111-1111"),
                    () => (options is { } o ? redactor.RedactCreditCard("4111-1111-1111-1111".AsSpan(), o) : redactor.RedactCreditCard("4111-1111-1111-1111".AsSpan())).ToString(),
                ]),
            new OptionsType<DateRedactorOptions, DateRedaction>(
                "Date", "*/**/****", DateRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { DateRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactDate(new DateTime(2023, 10, 5), o) : redactor.RedactDate(new DateTime(2023, 10, 5)),
                    () => options is { } o ? redactor.RedactDate(new DateOnly(2023, 10, 5), o) : redactor.RedactDate(new DateOnly(2023, 10, 5)),
                ]),
            new OptionsType<EmailAddressRedactorOptions, EmailAddressRedaction>(
                "EmailAddress", "*****@*******.***", EmailAddressRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { EmailAddressRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactEmailAddress("email@example.com", o) : redactor.RedactEmailAddress("email@example.com"),
                    () => (options is { } o ? redactor.RedactEmailAddress("email@example.com".AsSpan(), o) : redactor.RedactEmailAddress("email@example.com".AsSpan())).ToString(),
                ]),
            new OptionsType<IPv4AddressRedactorOptions, IPv4AddressRedaction>(
                "IPv4Address", "***.***.*.*", IPv4AddressRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { IPv4AddressRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactIPv4Address("192.168.1.1", o) : redactor.RedactIPv4Address("192.168.1.1"),
                    () => (options is { } o ? redactor.RedactIPv4Address("192.168.1.1".AsSpan(), o) : redactor.RedactIPv4Address("192.168.1.1".AsSpan())).ToString(),
                ]),
            new OptionsType<IPv6AddressRedactorOptions, IPv6AddressRedaction>(
                "IPv6Address", "****:****:****:****:****:****:****:****", IPv6AddressRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { IPv6AddressRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactIPv6Address("2001:0db8:85a3:0000:0000:8a2e:0370:7334", o) : redactor.RedactIPv6Address("2001:0db8:85a3:0000:0000:8a2e:0370:7334"),
                    () => (options is { } o ? redactor.RedactIPv6Address("2001:0db8:85a3:0000:0000:8a2e:0370:7334".AsSpan(), o) : redactor.RedactIPv6Address("2001:0db8:85a3:0000:0000:8a2e:0370:7334".AsSpan())).ToString(),
                ]),
            new OptionsType<MACAddressRedactorOptions, MACAddressRedaction>(
                "MACAddress", "**:**:**:**:**:**", MACAddressRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { MACAddressRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactMACAddress("00:1A:2B:3C:4D:5E", o) : redactor.RedactMACAddress("00:1A:2B:3C:4D:5E"),
                    () => (options is { } o ? redactor.RedactMACAddress("00:1A:2B:3C:4D:5E".AsSpan(), o) : redactor.RedactMACAddress("00:1A:2B:3C:4D:5E".AsSpan())).ToString(),
                ]),
            new OptionsType<PhoneNumberRedactorOptions, PhoneNumberRedaction>(
                "PhoneNumber", "***-***-****", PhoneNumberRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { PhoneNumberRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactPhoneNumber("123-456-7890", o) : redactor.RedactPhoneNumber("123-456-7890"),
                    () => (options is { } o ? redactor.RedactPhoneNumber("123-456-7890".AsSpan(), o) : redactor.RedactPhoneNumber("123-456-7890".AsSpan())).ToString(),
                ]),
            new OptionsType<StringRedactorOptions, StringRedaction>(
                "String", "*************", StringRedaction.FixedLength,
                (options, character) => options with { RedactionCharacter = character },
                (options, length) => options with { FixedLengthSize = length },
                (options, mode) => options with { RedactorType = mode },
                (redactorOptions, options) => redactorOptions with { StringRedactorOptions = options },
                (redactor, options) =>
                [
                    () => options is { } o ? redactor.RedactString("Hello, World!", o) : redactor.RedactString("Hello, World!"),
                    () => (options is { } o ? redactor.RedactString("Hello, World!".AsSpan(), o) : redactor.RedactString("Hello, World!".AsSpan())).ToString(),
                ]),
        ];

        private CultureInfo _existingCulture = CultureInfo.CurrentCulture;

        [TestInitialize]
        public void Initialize()
        {
            _existingCulture = CultureInfo.CurrentCulture;
            CultureInfo.CurrentCulture = TestCulture.Create("en-NZ");
        }

        [TestCleanup]
        public void Cleanup()
        {
            CultureInfo.CurrentCulture = _existingCulture;
        }

        // A new redaction type needs an entry in Types, or its options are not tested.
        [TestMethod]
        public void Types_ShouldCoverEveryRedactionType()
        {
            const string Suffix = "RedactorOptions";
            var expected = typeof(RedactorOptions).GetProperties()
                .Where(property => property.PropertyType.Name.EndsWith(Suffix))
                .Select(property => property.PropertyType.Name[..^Suffix.Length])
                .Order();

            Assert.AreEqual(string.Join(", ", expected), string.Join(", ", Types.Select(type => type.Name).Order()));
        }

        public static IEnumerable<(string Type, string Top, string TypeLevel, string Call)> PrecedenceCases()
        {
            foreach (var type in Types)
            {
                foreach (var top in TopSettings)
                {
                    foreach (var typeLevel in TypeSettings)
                    {
                        foreach (var call in CallSettings)
                        {
                            yield return (type.Name, top, typeLevel, call);
                        }
                    }
                }
            }
        }

        public static IEnumerable<(string Type, string Level, int Length)> InvalidLengthCases()
        {
            foreach (var type in Types)
            {
                foreach (var level in new[] { "top", "type", "call" })
                {
                    yield return (type.Name, level, 0);
                    yield return (type.Name, level, -1);
                }
            }
        }

        // The call options are used first, then the options of the type, then the top-level options, then the defaults.
        [TestMethod]
        [DynamicData(nameof(PrecedenceCases))]
        public void Options_ShouldUseTheMostSpecificLevel(string typeName, string top, string typeLevel, string call)
        {
            var type = Types.Single(t => t.Name == typeName);
            var redactor = new Redactor(type.Build(top, typeLevel));

            var character = CharacterOf(call, CallCharacter)
                ?? CharacterOf(typeLevel, TypeCharacter)
                ?? CharacterOf(top, TopCharacter)
                ?? Constants.DefaultRedactionCharacter;
            var length = LengthOf(call, CallLength)
                ?? LengthOf(typeLevel, TypeLength)
                ?? LengthOf(top, TopLength)
                ?? Constants.DefaultFixedLengthSize;

            // Each call setting that sets a mode sets the fixed-length mode. Without a mode in the call, the mode of the type level is used,
            // then the default mode of the type. The length has an effect only in the fixed-length mode.
            var expected = IsFixedLength(call) || IsFixedLength(typeLevel)
                ? new string(character, length)
                : type.DefaultOutput.Replace(Constants.DefaultRedactionCharacter, character);

            foreach (var redact in type.Calls(redactor, call))
            {
                Assert.AreEqual(expected, redact());
            }
        }

        [TestMethod]
        [DynamicData(nameof(InvalidLengthCases))]
        public void Options_WhenLengthIsLessThanOne_ShouldThrow(string typeName, string level, int length)
        {
            var type = Types.Single(t => t.Name == typeName);

            if (level == "call")
            {
                var redactor = new Redactor();
                foreach (var redact in type.CallsWithLength(redactor, length))
                {
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => redact());
                }
            }
            else
            {
                var options = level == "top"
                    ? new RedactorOptions { FixedLengthSize = length }
                    : type.BuildWithTypeLength(length);
                Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Redactor(options));
            }
        }

        // The character that a setting gives, or null when the setting does not set a character.
        private static char? CharacterOf(string setting, char value)
            => setting is "character" or "both" or "fixed length, character" or "fixed length, both" ? value : null;

        // The length that a setting gives, or null when the setting does not set a length.
        private static int? LengthOf(string setting, int value)
            => setting is "length" or "both" or "fixed length, length" or "fixed length, both" ? value : null;

        private static bool IsFixedLength(string setting)
            => setting.StartsWith("fixed length");

        private interface IOptionsType
        {
            string Name { get; }

            string DefaultOutput { get; }

            RedactorOptions Build(string top, string typeLevel);

            RedactorOptions BuildWithTypeLength(int length);

            Func<string>[] Calls(Redactor redactor, string call);

            Func<string>[] CallsWithLength(Redactor redactor, int length);
        }

        // How the tests set and use the options of one redaction type.
        private sealed class OptionsType<TOptions, TMode>(
            string name,
            string defaultOutput,
            TMode fixedLength,
            Func<TOptions, char, TOptions> withCharacter,
            Func<TOptions, int, TOptions> withLength,
            Func<TOptions, TMode, TOptions> withMode,
            Func<RedactorOptions, TOptions, RedactorOptions> withTypeOptions,
            Func<Redactor, TOptions?, Func<string>[]> calls) : IOptionsType
            where TOptions : struct
        {
            public string Name { get; } = name;

            public string DefaultOutput { get; } = defaultOutput;

            public RedactorOptions Build(string top, string typeLevel)
            {
                var options = new RedactorOptions();

                if (CharacterOf(top, TopCharacter) is { } topCharacter)
                {
                    options = options with { RedactionCharacter = topCharacter };
                }

                if (LengthOf(top, TopLength) is { } topLength)
                {
                    options = options with { FixedLengthSize = topLength };
                }

                if (typeLevel != "none")
                {
                    options = withTypeOptions(options, Set(new TOptions(), typeLevel, TypeCharacter, TypeLength));
                }

                return options;
            }

            public RedactorOptions BuildWithTypeLength(int length)
                => withTypeOptions(new RedactorOptions(), withLength(new TOptions(), length));

            public Func<string>[] Calls(Redactor redactor, string call) => call switch
            {
                "no options" => calls(redactor, null),
                "empty options" => calls(redactor, new TOptions()),
                _ => calls(redactor, Set(new TOptions(), call, CallCharacter, CallLength)),
            };

            public Func<string>[] CallsWithLength(Redactor redactor, int length)
                => calls(redactor, withLength(withMode(new TOptions(), fixedLength), length));

            private TOptions Set(TOptions options, string setting, char character, int length)
            {
                if (IsFixedLength(setting))
                {
                    options = withMode(options, fixedLength);
                }

                if (CharacterOf(setting, character) is { } c)
                {
                    options = withCharacter(options, c);
                }

                if (LengthOf(setting, length) is { } n)
                {
                    options = withLength(options, n);
                }

                return options;
            }
        }
    }
}
