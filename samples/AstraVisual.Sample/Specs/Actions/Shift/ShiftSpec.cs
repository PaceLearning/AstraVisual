namespace AstraVisual.Sample;

/// <summary>
/// Changes the mix of a population to new counts per trait while the state plays, the dots recolouring in place: a
/// generation of natural selection. Only a population component reacts.
/// </summary>
public sealed record ShiftSpec : StepActionSpec
{
    /// <summary>The id of the population that shifts, such as moths.</summary>
    public required string Component { get; init; }

    /// <summary>The new count of each trait, one per trait in the population's order, adding up to 1 to 100.</summary>
    public required IReadOnlyList<int> Counts { get; init; }
}
