using System.Text.Json;
using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// Reads and writes one of the sample's enums as its name in lowercase, such as <c>"small"</c>, refusing a name that
/// isn't one of its members with the members listed, the way the library reads a colour.
/// </summary>
/// <typeparam name="TEnum">The enum read and written.</typeparam>
public sealed class LowercaseEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    /// <inheritdoc/>
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var values = Enum.GetValues<TEnum>();
        var names = string.Join(", ", values.Select(value => value.ToString().ToLowerInvariant()));
        var name = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        var found = values.Where(value => string.Equals(value.ToString(), name, StringComparison.OrdinalIgnoreCase)).Select(value => (TEnum?)value).FirstOrDefault();

        if (name is null)
            throw new JsonException($"This needs to be text, one of {names}.");

        if (found is not { } value)
            throw new JsonException($"There is no '{name}'. It needs to be one of {names}.");

        return value;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString().ToLowerInvariant());
    }
}
