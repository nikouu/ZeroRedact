using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// IPV4 address redactor options.
    /// </summary>
    public readonly struct IPv4AddressRedactorOptions
    {
        private readonly char? _redactionCharacter;
        private readonly int? _fixedLengthSize;
        private readonly IPv4AddressRedaction? _redactorType;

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
        public IPv4AddressRedaction RedactorType
        {
            get => _redactorType ?? Constants.DefaultIPv4AddressRedactorOptions.RedactorType;
            init => _redactorType = value;
        }

        /// <summary>
        /// Constructs a new <see cref="IPv4AddressRedactorOptions"/> instance.
        /// </summary>
        public IPv4AddressRedactorOptions() { }

        internal ResolvedOptions<IPv4AddressRedaction> Resolve(in RedactorOptions redactorOptions)
            => new(redactorOptions, _redactionCharacter, _fixedLengthSize, RedactorType);

        internal ResolvedOptions<IPv4AddressRedaction> Resolve(in ResolvedOptions<IPv4AddressRedaction> resolvedOptions)
            => new(resolvedOptions, _redactionCharacter, _fixedLengthSize, _redactorType);
    }
}
