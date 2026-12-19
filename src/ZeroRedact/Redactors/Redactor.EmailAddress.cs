using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactEmailAddress(string emailAddress)
            => RedactEmailInternal(emailAddress, _emailAddressOptions);

        /// <inheritdoc />
        public string RedactEmailAddress(string emailAddress, EmailAddressRedactorOptions redactorOptions)
            => RedactEmailInternal(emailAddress, redactorOptions.Resolve(_emailAddressOptions));

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactEmailAddress(ReadOnlySpan<char> emailAddress)
            => RedactEmailInternal(emailAddress, _emailAddressOptions);
        /// <inheritdoc />
        /// 
        public ReadOnlySpan<char> RedactEmailAddress(ReadOnlySpan<char> emailAddress, EmailAddressRedactorOptions redactorOptions)
            => RedactEmailInternal(emailAddress, redactorOptions.Resolve(_emailAddressOptions));

        /// <inheritdoc />
        public string RedactEmailAddress(MailAddress emailAddress)
            => RedactEmailInternal(emailAddress.Address, _emailAddressOptions);

        /// <inheritdoc />
        public string RedactEmailAddress(MailAddress emailAddress, EmailAddressRedactorOptions redactorOptions)
            => RedactEmailInternal(emailAddress.Address, redactorOptions.Resolve(_emailAddressOptions));

        private static string RedactEmailInternal(ReadOnlySpan<char> emailAddress, in ResolvedOptions<EmailAddressRedaction> options)
        {
            try
            {
                // Previously there was a SkipValidation flag when MailAddress parsing was used.
                // However due to a breaking change in .NET 10 this meant there was a diffence in behaviour
                // between versions. To stay consistent the validation is used for all versions now.
                if (emailAddress.IsEmpty)
                {
                    return string.Empty;
                }

                if (!EmailAddressValidator.IsValidForRedaction(emailAddress))
                {
                    return options.FixedLengthRedaction;
                }

                return options.RedactorType switch
                {
                    EmailAddressRedaction.All => CreateAllRedaction(options.RedactionCharacter, emailAddress.Length),
                    EmailAddressRedaction.FixedLength => options.FixedLengthRedaction,
                    EmailAddressRedaction.Full => CreateFullEmailRedaction(emailAddress, options.RedactionCharacter),
                    EmailAddressRedaction.Username => CreateUsernameRedaction(emailAddress, options.RedactionCharacter),
                    EmailAddressRedaction.FirstHalfUsername => CreateHalfUsernameRedaction(emailAddress, options.RedactionCharacter),
                    EmailAddressRedaction.Middle => CreateMiddleRedaction(emailAddress, options.RedactionCharacter),
                    EmailAddressRedaction.MostUsername => CreateMostUsernameRedaction(emailAddress, options.RedactionCharacter),
                    EmailAddressRedaction.ShowFirstCharacters => CreateShowFirstCharactersRedaction(emailAddress, options.RedactionCharacter),
                    _ => throw new NotImplementedException()
                };
            }
            catch
            {
                return options.FixedLengthRedaction;
            }
        }

        private static unsafe string CreateFullEmailRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var finalDot = input.LastIndexOf('.');
                    var finalAtIndex = input.LastIndexOf('@');

                    outputBuffer.Fill(state.RedactionCharacter);
                    outputBuffer[finalDot] = '.';
                    outputBuffer[finalAtIndex] = '@';
                });

                return result;
            }
        }

        private static unsafe string CreateUsernameRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var finalAtIndex = input.LastIndexOf('@');
                    var domain = input[finalAtIndex..];

                    outputBuffer[..finalAtIndex].Fill(state.RedactionCharacter);
                    domain.CopyTo(outputBuffer[finalAtIndex..]);
                });

                return result;
            }
        }

        private static unsafe string CreateHalfUsernameRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var finalAtIndex = input.LastIndexOf('@');
                    var username = input[..finalAtIndex];
                    var domain = input[finalAtIndex..];

                    var halfLength = (int)Math.Ceiling(username.Length / 2d);

                    outputBuffer[..halfLength].Fill(state.RedactionCharacter);
                    username[halfLength..].CopyTo(outputBuffer[halfLength..]);
                    domain.CopyTo(outputBuffer[finalAtIndex..]);
                });

                return result;
            }
        }
        private static unsafe string CreateMiddleRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var finalAtIndex = input.LastIndexOf('@');
                    var username = input[..finalAtIndex];
                    var domain = input[finalAtIndex..];

                    var secondHalfUsernameIndex = username.Length - (int)Math.Ceiling(username.Length / 2d);
                    var halfDomain = (int)Math.Ceiling(domain.Length / 2d);
                    var secondHalfDomainIndex = finalAtIndex + halfDomain;

                    username[..secondHalfUsernameIndex].CopyTo(outputBuffer);
                    outputBuffer[secondHalfUsernameIndex..finalAtIndex].Fill(state.RedactionCharacter);
                    outputBuffer[finalAtIndex..secondHalfDomainIndex].Fill(state.RedactionCharacter);
                    domain[halfDomain..].CopyTo(outputBuffer[secondHalfDomainIndex..]);
                });

                return result;
            }
        }

        private static unsafe string CreateMostUsernameRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    var finalAtIndex = input.LastIndexOf('@');
                    var username = input[..finalAtIndex];
                    var domain = input[finalAtIndex..];


                    outputBuffer[..finalAtIndex].Fill(state.RedactionCharacter);
                    outputBuffer[0] = username[0];
                    outputBuffer[username.Length - 1] = username[^1];
                    domain.CopyTo(outputBuffer[finalAtIndex..]);
                });

                return result;
            }
        }

        private static unsafe string CreateShowFirstCharactersRedaction(ReadOnlySpan<char> emailAddress, char redactionCharacter)
        {
            // The input must be pinned for the duration of string.Create: its allocation can trigger a
            // GC that would otherwise move the underlying string, leaving the captured pointer dangling.
            fixed (char* valuePtr = emailAddress)
            {
                var redactorState = new RedactorState
                {
                    StartPointer = (IntPtr)valuePtr,
                    RedactionCharacter = redactionCharacter
                };

                var result = string.Create(emailAddress.Length, redactorState, static (outputBuffer, state) =>
                {
                    var input = new ReadOnlySpan<char>(state.StartPointer.ToPointer(), outputBuffer.Length);

                    outputBuffer.Fill(state.RedactionCharacter);

                    // first characters
                    var finalAtIndex = input.LastIndexOf('@');
                    outputBuffer[0] = input[0];
                    outputBuffer[finalAtIndex] = input[finalAtIndex];
                    outputBuffer[finalAtIndex + 1] = input[finalAtIndex + 1];

                    // domain
                    var finalDot = input.LastIndexOf('.');
                    input[finalDot..].CopyTo(outputBuffer[finalDot..]);
                });

                return result;
            }
        }
    }
}
