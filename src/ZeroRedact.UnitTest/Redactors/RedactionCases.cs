namespace ZeroRedact.UnitTest.Redactors
{
    // The expected output for each mode, for one valid input.
    public sealed class Row<TMode>(string input) : Dictionary<TMode, string>
        where TMode : struct, Enum
    {
        public string Input { get; } = input;
    }

    public static class RedactionCases
    {
        // A separate copy of the input, to check that redaction does not write into the input string.
        // https://stackoverflow.com/a/10779478
        // https://x.com/dotMorten/status/1848485810556879026
        public static string? Copy(string? input)
            => input is null ? null : new string(input.AsSpan());

        // Each mode is tested with each input. Empty input gives "", invalid input gives the fixed-length redaction.
        public static IEnumerable<(TMode Mode, string? Input, string Expected)> Build<TMode>(Row<TMode>[] valid, string[] invalid)
            where TMode : struct, Enum
        {
            foreach (var mode in Enum.GetValues<TMode>())
            {
                yield return (mode, "", "");
                yield return (mode, null, "");

                foreach (var row in valid)
                {
                    if (!row.TryGetValue(mode, out var expected))
                    {
                        throw new InvalidOperationException($"Row \"{row.Input}\" has no value for {mode}.");
                    }

                    yield return (mode, row.Input, expected);
                }

                foreach (var input in invalid)
                {
                    yield return (mode, input, "********");
                }
            }
        }
    }
}
