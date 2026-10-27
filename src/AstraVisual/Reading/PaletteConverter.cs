using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Reads and writes a <see cref="Palette"/> colour as its name in lowercase, such as <c>"red"</c>, refusing a name that
/// isn't in the palette instead of reading it as a number. Public because each app's source generated JSON context
/// creates it.
/// </summary>
public sealed class PaletteConverter : JsonConverter<Palette>
{
    /// <inheritdoc/>
    public override Palette Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var colours = Enum.GetValues<Palette>();
        var names = string.Join(", ", colours.Select(colour => colour.ToString().ToLowerInvariant()));
        var name = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        var found = colours.Where(colour => colour.ToString().ToLowerInvariant() == name).Select(colour => (Palette?)colour).FirstOrDefault();

        if (name is null)
            throw new JsonException($"A colour must be the name of one of the palette's colours, such as \"red\". The colours are: {names}.");

        if (found is not { } colour)
            throw new JsonException($"There is no colour '{name}'. The colours are: {names}.");

        return colour;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Palette value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString().ToLowerInvariant());
    }
}
