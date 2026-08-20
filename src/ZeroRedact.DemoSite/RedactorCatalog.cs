using System.Reflection;

namespace ZeroRedact.DemoSite
{
    /// <summary>
    /// How a redactor tile turns the shared demo input text into the method's first argument.
    /// </summary>
    public enum RedactorInputKind
    {
        String,
        Date
    }

    /// <summary>
    /// Everything a tile needs to render and invoke one redactor method, discovered once at startup.
    /// </summary>
    public sealed record RedactorTileInfo(
        string Name,
        MethodInfo Method,
        RedactorInputKind InputKind,
        IReadOnlyList<string> RedactionTypes,
        string DefaultRedactionType,
        IReadOnlyDictionary<string, object> OptionsByRedactionType,
        IReadOnlyList<string> WeightedRedactionTypes);

    /// <summary>
    /// Discovers the public Redact* methods on <see cref="Redactor"/> via reflection so new
    /// redactors show up in the demo automatically, without hand-maintaining a list.
    /// </summary>
    public static class RedactorCatalog
    {
        // Enum values that overwhelm the shuffle visually get a lower weight.
        private static readonly string[] DownWeightedRedactionTypes = ["All", "FixedLength"];

        public static IReadOnlyList<RedactorTileInfo> Tiles { get; } = BuildTiles();

        private static List<RedactorTileInfo> BuildTiles()
        {
            var candidates = typeof(Redactor).GetMethods()
                .Where(m => m.Name.StartsWith("Redact") &&
                            m.ReturnType == typeof(string) &&
                            m.GetParameters().Length == 2 &&
                            m.GetParameters()[1].ParameterType.Name.EndsWith("RedactorOptions"))
                .Select(m => (Method: m, InputKind: ClassifyInput(m.GetParameters()[0].ParameterType)))
                .Where(c => c.InputKind is not null);

            var tiles = new List<RedactorTileInfo>();

            foreach (var overloads in candidates.GroupBy(c => c.Method.Name))
            {
                // One tile per method name: prefer the string overload, then DateTime over DateOnly.
                var (method, inputKind) = overloads
                    .OrderBy(c => c.InputKind)
                    .ThenByDescending(c => c.Method.GetParameters()[0].ParameterType == typeof(DateTime))
                    .First();

                var optionsType = method.GetParameters()[1].ParameterType;
                var enumProperty = optionsType.GetProperties().FirstOrDefault(p => p.PropertyType.IsEnum);

                if (enumProperty is null)
                {
                    continue;
                }

                var redactionTypes = Enum.GetNames(enumProperty.PropertyType);
                var defaultRedactionType = redactionTypes
                    .FirstOrDefault(name => name.Equals("Full", StringComparison.OrdinalIgnoreCase))
                    ?? redactionTypes[0];

                var optionsByRedactionType = redactionTypes.ToDictionary(
                    name => name,
                    name => CreateOptions(optionsType, enumProperty, name));

                var weightedRedactionTypes = redactionTypes
                    .SelectMany(name => Enumerable.Repeat(name, IsDownWeighted(name) ? 1 : 3))
                    .ToList();

                tiles.Add(new RedactorTileInfo(
                    method.Name,
                    method,
                    inputKind!.Value,
                    redactionTypes,
                    defaultRedactionType,
                    optionsByRedactionType,
                    weightedRedactionTypes));
            }

            return tiles;
        }

        private static RedactorInputKind? ClassifyInput(Type parameterType)
        {
            if (parameterType == typeof(string))
            {
                return RedactorInputKind.String;
            }

            if (parameterType == typeof(DateTime) || parameterType == typeof(DateOnly))
            {
                return RedactorInputKind.Date;
            }

            // e.g. the MailAddress overload of RedactEmailAddress - the string overload covers it.
            return null;
        }

        private static object CreateOptions(Type optionsType, PropertyInfo enumProperty, string redactionTypeName)
        {
            // The options types are readonly structs with init-only setters; reflection can still
            // set the property on the boxed instance.
            var options = Activator.CreateInstance(optionsType)!;
            enumProperty.SetValue(options, Enum.Parse(enumProperty.PropertyType, redactionTypeName));
            return options;
        }

        private static bool IsDownWeighted(string redactionTypeName)
            => DownWeightedRedactionTypes.Contains(redactionTypeName, StringComparer.OrdinalIgnoreCase);
    }
}
