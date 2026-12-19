using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactIPv4Address(string ipAddress)
            => RedactIPv4Internal(ipAddress, _ipv4AddressOptions);

        /// <inheritdoc />
        public string RedactIPv4Address(string ipAddress, IPv4AddressRedactorOptions redactorOptions)
            => RedactIPv4Internal(ipAddress, redactorOptions.Resolve(_ipv4AddressOptions));

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactIPv4Address(ReadOnlySpan<char> ipAddress)
            => RedactIPv4Internal(ipAddress, _ipv4AddressOptions);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactIPv4Address(ReadOnlySpan<char> ipAddress, IPv4AddressRedactorOptions redactorOptions)
            => RedactIPv4Internal(ipAddress, redactorOptions.Resolve(_ipv4AddressOptions));

        private static string RedactIPv4Internal(ReadOnlySpan<char> ipAddress, in ResolvedOptions<IPv4AddressRedaction> options)
        {
            try
            {
                if (ipAddress.IsEmpty)
                {
                    return string.Empty;
                }

                if (!IPv4Validator.IsValidForRedaction(ipAddress))
                {
                    return options.FixedLengthRedaction;
                }

                return options.RedactorType switch
                {
                    IPv4AddressRedaction.All => CreateFixedLengthRedaction(options.RedactionCharacter, ipAddress.Length),
                    IPv4AddressRedaction.FixedLength => options.FixedLengthRedaction,
                    IPv4AddressRedaction.Full => CreateFullRedactionWithSymbols(ipAddress, options.RedactionCharacter),
                    IPv4AddressRedaction.ShowLastOctet => CreateShowLastOctetRedaction(ipAddress, options.RedactionCharacter),
                    _ => throw new NotImplementedException()
                };
            }
            catch
            {
                return options.FixedLengthRedaction;
            }
        }

        private static unsafe string CreateShowLastOctetRedaction(ReadOnlySpan<char> ipv4Address, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = ipv4Address)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(ipv4Address.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var lastDot = input.LastIndexOf('.');

                    for (int i = 0; i < lastDot; i++)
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

                    input[lastDot..].CopyTo(outputBuffer[lastDot..]);
                });

                return result;
            }
        }
    }
}
