using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactPhoneNumber(string phoneNumber)
           => RedactPhoneNumberInternal(phoneNumber, _phoneNumberOptions);

        /// <inheritdoc />
        public string RedactPhoneNumber(string phoneNumber, PhoneNumberRedactorOptions redactorOptions)
            => RedactPhoneNumberInternal(phoneNumber, redactorOptions.Resolve(_phoneNumberOptions));

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactPhoneNumber(ReadOnlySpan<char> phoneNumber)
            => RedactPhoneNumberInternal(phoneNumber, _phoneNumberOptions);

        /// <inheritdoc />
        public ReadOnlySpan<char> RedactPhoneNumber(ReadOnlySpan<char> phoneNumber, PhoneNumberRedactorOptions redactorOptions)
            => RedactPhoneNumberInternal(phoneNumber, redactorOptions.Resolve(_phoneNumberOptions));

        private static string RedactPhoneNumberInternal(ReadOnlySpan<char> phoneNumber, in ResolvedOptions<PhoneNumberRedaction> options)
        {
            try
            {
                if (phoneNumber.IsEmpty)
                {
                    return string.Empty;
                }

                if (!PhoneNumberValidator.IsValidForRedaction(phoneNumber))
                {
                    return options.FixedLengthRedaction;
                }

                return options.RedactorType switch
                {
                    PhoneNumberRedaction.All => CreateFixedLengthRedaction(options.RedactionCharacter, phoneNumber.Length),
                    PhoneNumberRedaction.FixedLength => options.FixedLengthRedaction,
                    PhoneNumberRedaction.Full => CreateFullRedactionWithSymbols(phoneNumber, options.RedactionCharacter),
                    PhoneNumberRedaction.ShowLastFour => CreateShowLastFourDigitRedaction(phoneNumber, options.RedactionCharacter),
                    _ => throw new NotImplementedException()
                };

            }
            catch
            {
                return options.FixedLengthRedaction;
            }
        }
    }
}
