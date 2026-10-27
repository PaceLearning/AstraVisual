using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Reads and writes a <see cref="Side"/> as its name in lowercase, such as <c>"left"</c>, refusing a name that isn't a
/// side instead of reading it as a number. Reading ignores case, so a side an app wrote before as <c>"Right"</c> still
/// reads. Public because each app's source generated JSON context creates it.
/// </summary>
public sealed class SideConverter : JsonConverter<Side>
{
    /// <inheritdoc/>
    public override Side Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var sides = Enum.GetValues<Side>();
        var names = string.Join(", ", sides.Select(side => $"\"{side.ToString().ToLowerInvariant()}\""));
        var name = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        var found = sides.Where(side => string.Equals(side.ToString(), name, StringComparison.OrdinalIgnoreCase)).Select(side => (Side?)side).FirstOrDefault();

        if (name is null)
            throw new JsonException($"A side must be one of {names}.");

        if (found is not { } side)
            throw new JsonException($"There is no side '{name}'. The sides are: {names}.");

        return side;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Side value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString().ToLowerInvariant());
    }
}
