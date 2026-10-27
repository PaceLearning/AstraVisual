using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Reads and writes a <see cref="Point"/>, refusing one that is missing <c>x</c> or <c>y</c> instead of reading the
/// missing value as 0. Public because each app's source generated JSON context creates it.
/// </summary>
public sealed class PointConverter : JsonConverter<Point>
{
    /// <inheritdoc/>
    public override Point Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var json = document.RootElement;
        var hasX = JsonValues.TryNumber(json, "x", out var x);
        var hasY = JsonValues.TryNumber(json, "y", out var y);

        if (json.ValueKind != JsonValueKind.Object)
            throw new JsonException("A place must be an object, such as { \"x\": 60, \"y\": 220 }.");

        if (!hasX)
            throw new JsonException("A place needs an x, as a number. Leave out the whole place to have the board lay it out.");

        if (!hasY)
            throw new JsonException("A place needs a y, as a number. Leave out the whole place to have the board lay it out.");

        return new Point(x, y);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Point value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("x", value.X);
        writer.WriteNumber("y", value.Y);
        writer.WriteEndObject();
    }
}
