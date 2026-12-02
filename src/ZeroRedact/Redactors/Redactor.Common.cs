using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// Implements redaction capabilities.
    /// </summary>
    [SkipLocalsInit]
    public sealed partial class Redactor : IRedactor
    {
        private readonly RedactorOptions _baseRedactorOptions;

        // Merging the per-type options with their parent produces the same result for the
        // lifetime of the instance, because RedactorOptions is immutable. Merge once here
        // rather than on every call that does not pass its own options.
        private readonly InternalCreditCardRedactorOptions _defaultCreditCardOptions;
        private readonly InternalDateRedactorOptions _defaultDateOptions;
        private readonly InternalEmailAddressRedactorOptions _defaultEmailAddressOptions;
        private readonly InternalIPv4AddressRedactorOptions _defaultIPv4AddressOptions;
        private readonly InternalIPv6AddressRedactorOptions _defaultIPv6AddressOptions;
        private readonly InternalMACAddressRedactorOptions _defaultMACAddressOptions;
        private readonly InternalPhoneNumberRedactorOptions _defaultPhoneNumberOptions;
        private readonly InternalStringRedactorOptions _defaultStringOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="Redactor"/> class.
        /// </summary>
        public Redactor() : this(Constants.DefaultRedactorOptions)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Redactor"/> class with the specified options.
        /// </summary>
        /// <param name="options">The options to configure the redactor.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="options"/> has a less than one <see cref="RedactorOptions.FixedLengthSize"/>.</exception>
        public Redactor(RedactorOptions options)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(options.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.CreditCardRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.DateRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.EmailAddressRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.IPv4AddressRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.IPv6AddressRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.MACAddressRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.PhoneNumberRedactorOptions.FixedLengthSize, 1);
            ArgumentOutOfRangeException.ThrowIfLessThan(options.StringRedactorOptions.FixedLengthSize, 1);

            _baseRedactorOptions = options;

            _defaultCreditCardOptions = new InternalCreditCardRedactorOptions(options);
            _defaultDateOptions = new InternalDateRedactorOptions(options);
            _defaultEmailAddressOptions = new InternalEmailAddressRedactorOptions(options);
            _defaultIPv4AddressOptions = new InternalIPv4AddressRedactorOptions(options);
            _defaultIPv6AddressOptions = new InternalIPv6AddressRedactorOptions(options);
            _defaultMACAddressOptions = new InternalMACAddressRedactorOptions(options);
            _defaultPhoneNumberOptions = new InternalPhoneNumberRedactorOptions(options);
            _defaultStringOptions = new InternalStringRedactorOptions(options);
        }

        private static string CreateAllRedaction(char character, int length)
        {
            return new string(character, length);
        }

        // CachedFixedLengthRedaction is only populated for a Redactor's own default options.
        // Per-call user options fall through to building the string, because most callers
        // never reach a fixed-length redaction.
        private static string CreateFixedLengthRedaction(in InternalCreditCardRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalDateRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalEmailAddressRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalIPv4AddressRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalIPv6AddressRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalMACAddressRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalPhoneNumberRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static string CreateFixedLengthRedaction(in InternalStringRedactorOptions options)
            => options.CachedFixedLengthRedaction ?? Constants.GetFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize);

        private static unsafe string CreateFullRedactionWithSymbols(ReadOnlySpan<char> input, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = input)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(input.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    for (int i = 0; i < input.Length; i++)
                    {
                        if (char.IsLetterOrDigit(input[i]))
                        {
                            outputBuffer[i] = state.RedactionCharacter;
                        }
                        else
                        {
                            outputBuffer[i] = input[i];
                        }
                    }
                });

                return result;
            }
        }

        private static unsafe string CreateShowLastFourDigitRedaction(ReadOnlySpan<char> input, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = input)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(input.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    // Deal with last four
                    var lastFourCount = 0;
                    var lastFourFinalIndex = 0;
                    for (int i = input.Length - 1; i >= 0; i--)
                    {
                        if (char.IsDigit(input[i]))
                        {
                            lastFourCount++;
                            outputBuffer[i] = input[i];
                            if (lastFourCount == 4)
                            {
                                lastFourFinalIndex = i;
                                break;
                            }
                        }
                        else
                        {
                            outputBuffer[i] = input[i];
                        }
                    }

                    // Fewer than four digits in total: redact every digit (preserving non-digits)
                    if (lastFourCount < 4)
                    {
                        for (int i = 0; i < input.Length; i++)
                        {
                            outputBuffer[i] = char.IsDigit(input[i]) ? state.RedactionCharacter : input[i];
                        }

                        return;
                    }

                    // Deal with remaining
                    for (int i = 0; i < lastFourFinalIndex; i++)
                    {
                        if (char.IsDigit(input[i]))
                        {
                            outputBuffer[i] = state.RedactionCharacter;
                        }
                        else
                        {
                            outputBuffer[i] = input[i];
                        }
                    }
                });

                return result;
            }
        }
    }
}
