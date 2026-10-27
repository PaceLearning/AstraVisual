using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// The named colours a component can be drawn in. Each is written in JSON as its name in lowercase, such as
/// <c>"red"</c>, and the board draws it with the matching <c>--av-palette-&lt;name&gt;</c> token, so it follows light
/// and dark mode.
/// </summary>
[JsonConverter(typeof(PaletteConverter))]
public enum Palette
{
    /// <summary>The board's own ink, black on a light page and white on a dark one.</summary>
    Ink,

    /// <summary>A quiet grey, for something in the background.</summary>
    Gray,

    /// <summary>Red.</summary>
    Red,

    /// <summary>Orange.</summary>
    Orange,

    /// <summary>Yellow, the usual sticky note.</summary>
    Yellow,

    /// <summary>Green.</summary>
    Green,

    /// <summary>Teal, between green and blue.</summary>
    Teal,

    /// <summary>Blue.</summary>
    Blue,

    /// <summary>Violet.</summary>
    Violet,

    /// <summary>Pink.</summary>
    Pink,
}
