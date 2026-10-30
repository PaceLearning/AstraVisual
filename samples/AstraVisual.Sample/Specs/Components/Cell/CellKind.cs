using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// What kind of cell is drawn, which picks its outline: a soft blob, a rounded box with a wall, or a capsule.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<CellKind>))]
public enum CellKind
{
    /// <summary>An animal cell, a soft blob.</summary>
    Animal,

    /// <summary>A plant cell, a rounded box, with a wall outside it when wall is listed.</summary>
    Plant,

    /// <summary>A bacterium, a capsule with no nucleus, with a tail when flagellum is listed.</summary>
    Bacterium,
}
