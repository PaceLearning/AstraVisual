using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// How a tinted part takes its colour.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<TintLook>))]
public enum TintLook
{
    /// <summary>The part filled in the colour's fill, its text in the colour.</summary>
    Fill,

    /// <summary>Only the part's outline, or a band at its left edge, in the colour and thicker.</summary>
    Ring,

    /// <summary>The part faint in the colour, for wasted or discarded.</summary>
    Faint,
}
