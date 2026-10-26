namespace AstraVisual;

/// <summary>
/// Builds the paths that problems are reported at.
/// </summary>
internal static class JsonPaths
{
    /// <summary>The path of <paramref name="property"/> inside <paramref name="path"/>, such as <c>components[3].type</c>.</summary>
    public static string Property(string path, string property)
    {
        return path.Length == 0 ? property : $"{path}.{property}";
    }

    /// <summary>
    /// Joins <paramref name="path"/> with a property name from a FluentValidation failure, written the way the JSON is,
    /// so <c>Label</c> inside <c>components[3]</c> becomes <c>components[3].label</c>.
    /// </summary>
    public static string Validation(string path, string propertyName)
    {
        var segments = propertyName.Split('.').Select(segment => segment.Length == 0 ? segment : char.ToLowerInvariant(segment[0]) + segment[1..]);

        return Join(path, string.Join('.', segments));
    }

    /// <summary>
    /// Joins <paramref name="path"/> with a path from a <see cref="System.Text.Json.JsonException"/>, which starts at
    /// <c>$</c> for the value being read, so <c>$.label</c> inside <c>components[3]</c> becomes <c>components[3].label</c>.
    /// </summary>
    public static string Join(string path, string? exceptionPath)
    {
        var inner = exceptionPath is null ? "" : exceptionPath.TrimStart('$').TrimStart('.');

        if (inner.Length == 0)
            return path;

        if (path.Length == 0 || inner[0] == '[')
            return path + inner;

        return $"{path}.{inner}";
    }
}
