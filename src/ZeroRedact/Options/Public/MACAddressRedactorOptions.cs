using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// MAC address redactor options.
    /// </summary>
    public readonly struct MACAddressRedactorOptions
    {
        private readonly char? _redactionCharacter;
        private readonly int? _fixedLengthSize;
        private readonly MACAddressRedaction? _redactorType;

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
        public MACAddressRedaction RedactorType
        {
            get => _redactorType ?? Constants.DefaultMACAddressRedactorOptions.RedactorType;
            init => _redactorType = value;
        }

        /// <summary>
        /// Constructs a new <see cref="MACAddressRedactorOptions"/> instance.
        /// </summary>
        public MACAddressRedactorOptions() { }

        internal ResolvedOptions<MACAddressRedaction> Resolve(in RedactorOptions redactorOptions)
            => new(redactorOptions, _redactionCharacter, _fixedLengthSize, RedactorType);

        internal ResolvedOptions<MACAddressRedaction> Resolve(in ResolvedOptions<MACAddressRedaction> resolvedOptions)
            => new(resolvedOptions, _redactionCharacter, _fixedLengthSize, _redactorType);
    }
}
