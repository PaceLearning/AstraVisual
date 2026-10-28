using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// Which way a membrane runs across the board.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<MembraneDirection>))]
public enum MembraneDirection
{
    /// <summary>Top to bottom, a wall between left and right.</summary>
    Vertical,

    /// <summary>Left to right, a wall between above and below.</summary>
    Horizontal,
}
