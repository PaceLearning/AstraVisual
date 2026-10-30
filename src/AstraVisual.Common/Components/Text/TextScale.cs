using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// How big a text's words are.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<TextScale>))]
public enum TextScale
{
    /// <summary>The usual size, for a line of explanation.</summary>
    Medium,

    /// <summary>Small, for a footnote.</summary>
    Small,

    /// <summary>Large, for a heading.</summary>
    Large,

    /// <summary>Huge, for a title.</summary>
    Huge,
}
