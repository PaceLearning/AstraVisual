using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Reads and writes an <see cref="Anchor"/>: a string is a component id, or an id, a <c>#</c> and a part, and an object is
/// a place. Public because each app's source generated JSON context creates it.
/// </summary>
public sealed class AnchorConverter : JsonConverter<Anchor>
{
    /// <inheritdoc/>
    public override Anchor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var json = document.RootElement;
        var id = json.ValueKind == JsonValueKind.String ? json.GetString() : null;
        var hasX = JsonValues.TryNumber(json, "x", out var x);
        var hasY = JsonValues.TryNumber(json, "y", out var y);

        if (json.ValueKind is not (JsonValueKind.String or JsonValueKind.Object))
            throw new JsonException("An anchor must be a component id, such as \"cache\", or a place, such as { \"x\": 40, \"y\": 40 }.");

        if (id is { Length: 0 })
            throw new JsonException("An anchor needs a component id, such as \"cache\".");

        if (id is not null && id.StartsWith('#'))
            throw new JsonException("A part anchor needs the component's id before the #, such as \"cell#nucleus\".");

        if (id is not null)
            return Anchor.OnComponent.Parse(id);

        if (!hasX)
            throw new JsonException("A place needs an x, as a number.");

        if (!hasY)
            throw new JsonException("A place needs a y, as a number.");

        return new Anchor.AtPoint(new Point(x, y));
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Anchor value, JsonSerializerOptions options)
    {
        if (value is Anchor.OnComponent component)
            writer.WriteStringValue(component.Written);

        if (value is Anchor.AtPoint { Point: var point })
        {
            writer.WriteStartObject();
            writer.WriteNumber("x", point.X);
            writer.WriteNumber("y", point.Y);
            writer.WriteEndObject();
        }
    }
}
