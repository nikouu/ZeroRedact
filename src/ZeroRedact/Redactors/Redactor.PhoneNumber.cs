using ZeroRedact.Options.Internal;
using ZeroRedact.Validators;

namespace ZeroRedact
{
    public partial class Redactor
    {
        /// <inheritdoc />
        public string RedactPhoneNumber(ReadOnlySpan<char> phoneNumber)
            => RedactPhoneNumberInternal(phoneNumber, _defaultPhoneNumberOptions);

        /// <inheritdoc />
        public string RedactPhoneNumber(ReadOnlySpan<char> phoneNumber, PhoneNumberRedactorOptions redactorOptions)
            => RedactPhoneNumberInternal(phoneNumber, redactorOptions);

        private string RedactPhoneNumberInternal(ReadOnlySpan<char> phoneNumber, in PhoneNumberRedactorOptions redactorOptions)
        {
            var internalOptions = new InternalPhoneNumberRedactorOptions(_baseRedactorOptions, redactorOptions);
            return RedactPhoneNumberInternal(phoneNumber, internalOptions);
        }

        private static string RedactPhoneNumberInternal(ReadOnlySpan<char> phoneNumber, in InternalPhoneNumberRedactorOptions options)
        {
            if (phoneNumber.IsEmpty)
            {
                return string.Empty;
            }

            if (!PhoneNumberValidator.IsValidForRedaction(phoneNumber))
            {
                return CreateFixedLengthRedaction(options);
            }

            return options.RedactorType switch
            {
                PhoneNumberRedaction.All => CreateAllRedaction(options.RedactionCharacter, phoneNumber.Length),
                PhoneNumberRedaction.FixedLength => CreateFixedLengthRedaction(options),
                PhoneNumberRedaction.Full => CreateFullRedactionWithSymbols(phoneNumber, options.RedactionCharacter),
                PhoneNumberRedaction.ShowLastFour => CreateShowLastFourDigitRedaction(phoneNumber, options.RedactionCharacter),
                _ => throw new NotImplementedException()
            };
        }
    }
}
