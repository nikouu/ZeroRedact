using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// Credit card redactor options.
    /// </summary>
    public readonly struct CreditCardRedactorOptions
    {
        private readonly char? _redactionCharacter;
        private readonly int? _fixedLengthSize;
        private readonly CreditCardRedaction? _redactorType;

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
        public CreditCardRedaction RedactorType
        {
            get => _redactorType ?? Constants.DefaultCreditCardRedactorOptions.RedactorType;
            init => _redactorType = value;
        }

        /// <summary>
        /// Constructs a new <see cref="CreditCardRedactorOptions"/> instance.
        /// </summary>
        public CreditCardRedactorOptions() { }

        internal ResolvedOptions<CreditCardRedaction> Resolve(in RedactorOptions redactorOptions)
            => new(redactorOptions, _redactionCharacter, _fixedLengthSize, RedactorType);

        internal ResolvedOptions<CreditCardRedaction> Resolve(in ResolvedOptions<CreditCardRedaction> resolvedOptions)
            => new(resolvedOptions, _redactionCharacter, _fixedLengthSize, _redactorType);
    }
}
