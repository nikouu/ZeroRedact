using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactIPv6Address(string ipAddress)
            => RedactIPv6Internal(ipAddress, _ipv6AddressOptions);

        /// <inheritdoc />
        public string RedactIPv6Address(string ipAddress, IPv6AddressRedactorOptions redactorOptions)
            => RedactIPv6Internal(ipAddress, redactorOptions.Resolve(_ipv6AddressOptions));

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactIPv6Address(ReadOnlySpan<char> ipAddress)
            => RedactIPv6Internal(ipAddress, _ipv6AddressOptions);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactIPv6Address(ReadOnlySpan<char> ipAddress, IPv6AddressRedactorOptions redactorOptions)
            => RedactIPv6Internal(ipAddress, redactorOptions.Resolve(_ipv6AddressOptions));

        private static string RedactIPv6Internal(ReadOnlySpan<char> ipAddress, in ResolvedOptions<IPv6AddressRedaction> options)
        {
            try
            {
                if (ipAddress.IsEmpty)
                {
                    return string.Empty;
                }

                if (!IPv6Validator.IsValidForRedaction(ipAddress))
                {
                    return options.FixedLengthRedaction;
                }

                return options.RedactorType switch
                {
                    IPv6AddressRedaction.All => CreateFixedLengthRedaction(options.RedactionCharacter, ipAddress.Length),
                    IPv6AddressRedaction.FixedLength => options.FixedLengthRedaction,
                    IPv6AddressRedaction.Full => CreateFullRedactionWithSymbols(ipAddress, options.RedactionCharacter),
                    IPv6AddressRedaction.ShowLastQuartet => CreateShowLastQuartetRedaction(ipAddress, options.RedactionCharacter),
                    _ => throw new NotImplementedException()
                };
            }
            catch
            {
                return options.FixedLengthRedaction;
            }
        }

        private static unsafe string CreateShowLastQuartetRedaction(ReadOnlySpan<char> ipv6Address, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = ipv6Address)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(ipv6Address.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    // A zone names the local network interface, such as "%eth0". It is not part of the address, so it is redacted.
                    var zoneSeparator = input.IndexOf('%');
                    var addressLength = zoneSeparator == -1 ? input.Length : zoneSeparator;

                    // An IPv6 address can end with an IPv4 address: "::ffff:192.168.1.1". Only its last octet is shown.
                    var lastSeparator = input[..addressLength].LastIndexOfAny(':', '.');

                    for (int i = 0; i < input.Length; i++)
                    {
                        var isShown = i > lastSeparator && i < addressLength;

                        if (!isShown && char.IsLetterOrDigit(input[i]))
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
