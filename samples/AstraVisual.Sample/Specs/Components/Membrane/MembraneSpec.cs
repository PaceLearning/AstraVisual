using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The phospholipid bilayer as a wall between two sides, with channels, pumps and carriers set into it that a state
/// can open: the backdrop of every "in or out of the cell" picture.
/// </summary>
public sealed record MembraneSpec : ComponentSpec
{
    /// <summary>The size a membrane takes when it gives none, in board units; a horizontal one wants 400 by 80.</summary>
    public static readonly Size DefaultSize = new(80, 400);

    /// <summary>Which way the wall runs; without one, vertical.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public MembraneDirection Direction { get; init; }

    /// <summary>The proteins set into the wall, spaced evenly along it, in the order a pick counts them. At most 4.</summary>
    public IReadOnlyList<MembraneChannel>? Channels { get; init; }

    /// <summary>A name at the start of the wall, such as cell membrane. At most 40 characters.</summary>
    public string? Label { get; init; }
}
