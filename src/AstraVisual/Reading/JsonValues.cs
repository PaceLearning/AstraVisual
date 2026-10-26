using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads single values out of JSON objects.
/// </summary>
internal static class JsonValues
{
    /// <summary>
    /// Gets the number in <paramref name="property"/> of <paramref name="json"/>, returning false when it is missing, not
    /// a number, or <paramref name="json"/> is not an object at all.
    /// </summary>
    public static bool TryNumber(JsonElement json, string property, out double value)
    {
        if (json.ValueKind == JsonValueKind.Object && json.TryGetProperty(property, out var number) && number.ValueKind == JsonValueKind.Number)
        {
            value = number.GetDouble();
            return true;
        }

        value = 0;
        return false;
    }
}
