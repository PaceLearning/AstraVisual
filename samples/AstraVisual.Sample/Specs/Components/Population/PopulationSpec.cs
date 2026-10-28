using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A population of individuals as a grid of dots coloured by trait, whose mix a state can shift: the picture of natural
/// selection that says "the mix changes over generations" without a number.
/// </summary>
public sealed record PopulationSpec : ComponentSpec
{
    /// <summary>The size a population takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 220);

    /// <summary>The kinds of individual, each with a name and a colour. From 2 to 4.</summary>
    public required IReadOnlyList<PopulationTrait> Traits { get; init; }

    /// <summary>How many of each trait at the start, one per trait, each 0 or more, adding up to 1 to 100.</summary>
    public required IReadOnlyList<int> Counts { get; init; }

    /// <summary>A name under the grid, such as generation 1. At most 40 characters.</summary>
    public string? Label { get; init; }

    /// <summary>Whether individuals of different traits are interspersed rather than blocked together; without one, they are.</summary>
    public bool Mixed { get; init; } = true;

    /// <summary>The ground the dots sit on, such as bark; without one, none.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public PopulationGround Ground { get; init; }

    /// <summary>How dark the ground is, from 0 the palest to 100 the darkest; 20 when left out.</summary>
    public int Tone { get; init; } = 20;
}
