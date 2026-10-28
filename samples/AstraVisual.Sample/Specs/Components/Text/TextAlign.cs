using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// Which way a text's words line up in their box.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<TextAlign>))]
public enum TextAlign
{
    /// <summary>In the middle.</summary>
    Centre,

    /// <summary>Against the left edge.</summary>
    Left,

    /// <summary>Against the right edge.</summary>
    Right,
}
