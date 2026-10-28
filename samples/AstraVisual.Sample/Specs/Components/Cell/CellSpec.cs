using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A cell with its organelles drawn in fixed places, each with a name, that a state can pick out one at a time: the
/// first picture in a biology course, and the one it comes back to in energy, genetics and division.
/// </summary>
public sealed record CellSpec : ComponentSpec
{
    /// <summary>The size a cell takes when it gives none, in board units. A bacterium looks right at 240 by 140.</summary>
    public static readonly Size DefaultSize = new(360, 300);

    /// <summary>What kind of cell: animal, plant or bacterium.</summary>
    public required CellKind Kind { get; init; }

    /// <summary>Which parts are drawn, in the order a pick counts them. From 1 to 12, no repeats.</summary>
    public required IReadOnlyList<CellPart> Parts { get; init; }

    /// <summary>Whether every part's name shows all the time; otherwise a name shows only while its part is picked.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Named { get; init; }

    /// <summary>A name under the cell, such as animal cell. At most 40 characters.</summary>
    public string? Label { get; init; }

    /// <summary>The state of mitosis the chromosomes are drawn in, for a filmstrip of cells; without one, no chromosomes.</summary>
    public CellPhase? Phase { get; init; }
}
