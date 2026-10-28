using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// Which way an array's cells run.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<Direction>))]
public enum Direction
{
    /// <summary>Side by side, left to right.</summary>
    Row,

    /// <summary>One under another, top to bottom.</summary>
    Column,
}
