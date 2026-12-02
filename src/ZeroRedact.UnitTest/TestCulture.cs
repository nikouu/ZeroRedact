using System.Globalization;

namespace ZeroRedact.UnitTest
{
    internal static class TestCulture
    {
        // The short date pattern of a culture comes from the machine, and it changes between versions of the culture data.
        // For example, "en-NZ" can be "d/MM/yyyy" or "dd/MM/yyyy". The tests set the pattern, so the results are the same on each machine.
        public static CultureInfo Create(string? cultureName)
        {
            if (cultureName is null)
            {
                return CultureInfo.InvariantCulture;
            }

            var culture = new CultureInfo(cultureName, useUserOverride: false);

            culture.DateTimeFormat.ShortDatePattern = cultureName switch
            {
                "en-NZ" => "d/MM/yyyy",
                "en-US" => "M/d/yyyy",
                "ja-JP" => "yyyy/MM/dd",
                _ => throw new ArgumentOutOfRangeException(nameof(cultureName), cultureName, "Add the short date pattern for this culture.")
            };

            return culture;
        }
    }
}
