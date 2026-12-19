using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// Phone number redactor options.
    /// </summary>
    public readonly struct PhoneNumberRedactorOptions
    {
        private readonly char? _redactionCharacter;
        private readonly int? _fixedLengthSize;
        private readonly PhoneNumberRedaction? _redactorType;

        /// <summary>
        /// The character used for the redaction.
        /// </summary>
        public char RedactionCharacter
        {
            get => _redactionCharacter ?? Constants.DefaultRedactionCharacter;
            init => _redactionCharacter = value;
        }

        /// <summary>
        /// The fixed length size of the redaction.
        /// </summary>
        public int FixedLengthSize
        {
            get => _fixedLengthSize ?? Constants.DefaultFixedLengthSize;
            init => _fixedLengthSize = value;
        }

        /// <summary>
        /// The type of redactor to apply.
        /// </summary>
        public PhoneNumberRedaction RedactorType
        {
            get => _redactorType ?? Constants.DefaultPhoneNumberRedactorOptions.RedactorType;
            init => _redactorType = value;
        }

        /// <summary>
        /// Constructs a new <see cref="PhoneNumberRedactorOptions"/> instance.
        /// </summary>
        public PhoneNumberRedactorOptions() { }

        internal ResolvedOptions<PhoneNumberRedaction> Resolve(in RedactorOptions redactorOptions)
            => new(redactorOptions, _redactionCharacter, _fixedLengthSize, RedactorType);

        internal ResolvedOptions<PhoneNumberRedaction> Resolve(in ResolvedOptions<PhoneNumberRedaction> resolvedOptions)
            => new(resolvedOptions, _redactionCharacter, _fixedLengthSize, _redactorType);
    }
}