using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Reads and writes a <see cref="Size"/>, refusing one that is missing <c>width</c> or <c>height</c> instead of reading
/// the missing value as 0. Public because each app's source generated JSON context creates it.
/// </summary>
public sealed class SizeConverter : JsonConverter<Size>
{
    /// <inheritdoc/>
    public override Size Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var json = document.RootElement;
        var hasWidth = JsonValues.TryNumber(json, "width", out var width);
        var hasHeight = JsonValues.TryNumber(json, "height", out var height);

        if (json.ValueKind != JsonValueKind.Object)
            throw new JsonException("A size must be an object, such as { \"width\": 200, \"height\": 110 }.");

        if (!hasWidth)
            throw new JsonException("A size needs a width, as a number. Leave out the whole size to use the default.");

        if (!hasHeight)
            throw new JsonException("A size needs a height, as a number. Leave out the whole size to use the default.");

        return new Size(width, height);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Size value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("width", value.Width);
        writer.WriteNumber("height", value.Height);
        writer.WriteEndObject();
    }
}
