using ZeroRedact.Options.Internal;

namespace ZeroRedact
{
    /// <summary>
    /// IPv6 address redactor options.
    /// </summary>
    public readonly struct IPv6AddressRedactorOptions
    {
        private readonly char? _redactionCharacter;
        private readonly int? _fixedLengthSize;
        private readonly IPv6AddressRedaction? _redactorType;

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
        public IPv6AddressRedaction RedactorType
        {
            get => _redactorType ?? Constants.DefaultIPv6AddressRedactorOptions.RedactorType;
            init => _redactorType = value;
        }

        /// <summary>
        /// Constructs a new <see cref="IPv6AddressRedactorOptions"/> instance.
        /// </summary>
        public IPv6AddressRedactorOptions() { }

        internal ResolvedOptions<IPv6AddressRedaction> Resolve(in RedactorOptions redactorOptions)
            => new(redactorOptions, _redactionCharacter, _fixedLengthSize, RedactorType);

        internal ResolvedOptions<IPv6AddressRedaction> Resolve(in ResolvedOptions<IPv6AddressRedaction> resolvedOptions)
            => new(resolvedOptions, _redactionCharacter, _fixedLengthSize, _redactorType);
    }
}
