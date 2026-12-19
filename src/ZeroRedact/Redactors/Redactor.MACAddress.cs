using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactMACAddress(string macAddress)
            => RedactMACAddressInternal(macAddress, _macAddressOptions);

        /// <inheritdoc />
        public string RedactMACAddress(string macAddress, MACAddressRedactorOptions redactorOptions)
            => RedactMACAddressInternal(macAddress, redactorOptions.Resolve(_macAddressOptions));

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactMACAddress(ReadOnlySpan<char> macAddress)
            => RedactMACAddressInternal(macAddress, _macAddressOptions);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactMACAddress(ReadOnlySpan<char> macAddress, MACAddressRedactorOptions redactorOptions)
            => RedactMACAddressInternal(macAddress, redactorOptions.Resolve(_macAddressOptions));

        private static string RedactMACAddressInternal(ReadOnlySpan<char> macAddress, in ResolvedOptions<MACAddressRedaction> options)
        {
            try
            {
                if (macAddress.IsEmpty)
                {
                    return string.Empty;
                }

                if (!MACAddressValidator.IsValidForRedaction(macAddress))
                {
                    return options.FixedLengthRedaction;
                }

                return options.RedactorType switch
                {
                    MACAddressRedaction.All => CreateFixedLengthRedaction(options.RedactionCharacter, macAddress.Length),
                    MACAddressRedaction.FixedLength => options.FixedLengthRedaction,
                    MACAddressRedaction.Full => CreateFullRedactionWithSymbols(macAddress, options.RedactionCharacter),
                    MACAddressRedaction.ShowLastByte => CreateShowLastByteRedaction(macAddress, options.RedactionCharacter),
                    _ => throw new NotImplementedException()
                };
            }
            catch
            {
                return options.FixedLengthRedaction;
            }
        }

        private static unsafe string CreateShowLastByteRedaction(ReadOnlySpan<char> macAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = macAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(macAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var lastSeparator = input.LastIndexOfAny(':', '-');

                    for (int i = 0; i < lastSeparator; i++)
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

                    input[lastSeparator..].CopyTo(outputBuffer[lastSeparator..]);
                });

                return result;
            }
        }
    }
}
