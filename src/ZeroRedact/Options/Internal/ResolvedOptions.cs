namespace ZeroRedact.Options.Internal
{
    internal readonly struct ResolvedOptions<TMode> where TMode : struct, Enum
    {
        private readonly string? _fixedLengthRedaction;

        public char RedactionCharacter { get; }

        public int FixedLengthSize { get; }

        public TMode RedactorType { get; }

        public string FixedLengthRedaction => _fixedLengthRedaction ?? Redactor.CreateFixedLengthRedaction(RedactionCharacter, FixedLengthSize);

        // The options of one type over the values of the whole redactor. The Redactor constructor resolves these one time.
        public ResolvedOptions(in RedactorOptions redactorOptions, char? redactionCharacter, int? fixedLengthSize, TMode redactorType)
        {
            RedactionCharacter = redactionCharacter ?? redactorOptions.RedactionCharacter;
            FixedLengthSize = fixedLengthSize ?? redactorOptions.FixedLengthSize;
            RedactorType = redactorType;
            _fixedLengthRedaction = Redactor.CreateFixedLengthRedaction(RedactionCharacter, FixedLengthSize);
        }

        // The options of one call over the resolved options of the redactor.
        public ResolvedOptions(in ResolvedOptions<TMode> resolvedOptions, char? redactionCharacter, int? fixedLengthSize, TMode? redactorType)
        {
            if (fixedLengthSize is int size)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(size, 1, nameof(FixedLengthSize));
            }

            RedactionCharacter = redactionCharacter ?? resolvedOptions.RedactionCharacter;
            FixedLengthSize = fixedLengthSize ?? resolvedOptions.FixedLengthSize;
            RedactorType = redactorType ?? resolvedOptions.RedactorType;

            if (RedactionCharacter == resolvedOptions.RedactionCharacter && FixedLengthSize == resolvedOptions.FixedLengthSize)
            {
                _fixedLengthRedaction = resolvedOptions._fixedLengthRedaction;
            }
        }
    }
}
