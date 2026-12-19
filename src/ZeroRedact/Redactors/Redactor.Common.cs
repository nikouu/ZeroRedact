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
        private readonly ResolvedOptions<CreditCardRedaction> _creditCardOptions;
        private readonly ResolvedOptions<DateRedaction> _dateOptions;
        private readonly ResolvedOptions<EmailAddressRedaction> _emailAddressOptions;
        private readonly ResolvedOptions<IPv4AddressRedaction> _ipv4AddressOptions;
        private readonly ResolvedOptions<IPv6AddressRedaction> _ipv6AddressOptions;
        private readonly ResolvedOptions<MACAddressRedaction> _macAddressOptions;
        private readonly ResolvedOptions<PhoneNumberRedaction> _phoneNumberOptions;
        private readonly ResolvedOptions<StringRedaction> _stringOptions;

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

            _creditCardOptions = options.CreditCardRedactorOptions.Resolve(options);
            _dateOptions = options.DateRedactorOptions.Resolve(options);
            _emailAddressOptions = options.EmailAddressRedactorOptions.Resolve(options);
            _ipv4AddressOptions = options.IPv4AddressRedactorOptions.Resolve(options);
            _ipv6AddressOptions = options.IPv6AddressRedactorOptions.Resolve(options);
            _macAddressOptions = options.MACAddressRedactorOptions.Resolve(options);
            _phoneNumberOptions = options.PhoneNumberRedactorOptions.Resolve(options);
            _stringOptions = options.StringRedactorOptions.Resolve(options);
        }

        private static string CreateAllRedaction(char character, int length)
        {
            return new string(character, length);
        }

        internal static string CreateFixedLengthRedaction(char character, int length)
        {
            if (character == Constants.DefaultRedactionCharacter && length == Constants.DefaultFixedLengthSize)
            {
                return Constants.DefaultRedactionString;
            }

            return CreateAllRedaction(character, length);
        }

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
