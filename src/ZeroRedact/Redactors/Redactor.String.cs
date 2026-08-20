using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactString(string value)
            => RedactStringInternal(value);

        /// <inheritdoc />
        public string RedactString(string value, StringRedactorOptions redactorOptions)
            => RedactStringInternal(value, redactorOptions);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactString(ReadOnlySpan<char> value)
            => RedactStringInternal(value);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactString(ReadOnlySpan<char> value, StringRedactorOptions redactorOptions)
            => RedactStringInternal(value, redactorOptions);

        private string RedactStringInternal(ReadOnlySpan<char> value)
        {
            var internalOptions = new InternalStringRedactorOptions(_baseRedactorOptions);
            return RedactStringInternal(value, internalOptions);
        }

        private string RedactStringInternal(ReadOnlySpan<char> value, in StringRedactorOptions options)
        {
            var internalOptions = new InternalStringRedactorOptions(_baseRedactorOptions, options);
            return RedactStringInternal(value, internalOptions);
        }

        private static string RedactStringInternal(ReadOnlySpan<char> value, in InternalStringRedactorOptions options)
        {
            if (value.IsEmpty)
            {
                return string.Empty;
            }

            return options.RedactorType switch
            {
                StringRedaction.All => CreateAllRedaction(options.RedactionCharacter, value.Length),
                StringRedaction.FixedLength => CreateFixedLengthRedaction(options.RedactionCharacter, options.FixedLengthSize),
                StringRedaction.FirstHalf => CreateFirstHalfStringRedaction(value, options.RedactionCharacter),
                StringRedaction.SecondHalf => CreateSecondHalfStringRedaction(value, options.RedactionCharacter),
                StringRedaction.IgnoreSymbols => CreateFullRedactionWithSymbols(value, options.RedactionCharacter),
                StringRedaction.ShowFirstAndLast => CreateShowFirstAndLastRedaction(value, options.RedactionCharacter),
                _ => throw new NotImplementedException()
            };
        }

        private static unsafe string CreateFirstHalfStringRedaction(ReadOnlySpan<char> value, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = value)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(value.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);
                    var halfLength = (input.Length + 1) / 2;

                    outputBuffer[..halfLength].Fill(state.RedactionCharacter);
                    input[halfLength..].CopyTo(outputBuffer[halfLength..]);
                });

                return result;
            }
        }

        private static unsafe string CreateSecondHalfStringRedaction(ReadOnlySpan<char> value, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = value)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(value.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);
                    var halfLength = (input.Length + 1) / 2;

                    var secondHalfLength = outputBuffer.Length - halfLength;

                    outputBuffer[secondHalfLength..].Fill(state.RedactionCharacter);
                    input[..secondHalfLength].CopyTo(outputBuffer[..secondHalfLength]);
                });

                return result;
            }
        }

        // Note that:
        // - Length 1: Shows the single character (first and last are the same)
        // - Length 2: Shows both characters (no middle to redact)
        private static unsafe string CreateShowFirstAndLastRedaction(ReadOnlySpan<char> value, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = value)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(value.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    // Micro-optimisation for short strings
                    if (outputBuffer.Length <= 2)
                    {
                        input.CopyTo(outputBuffer);
                        return;
                    }

                    outputBuffer.Fill(state.RedactionCharacter);
                    outputBuffer[0] = input[0];
                    outputBuffer[^1] = input[^1];
                });

                return result;
            }
        }
    }
}
