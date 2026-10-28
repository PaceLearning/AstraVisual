namespace AstraVisual.Sample;

/// <summary>
/// Takes some individuals of each trait out of a population while the state plays, leaving empty rings where they were:
/// the picture of uneven survival. Only a population component reacts.
/// </summary>
public sealed record CullSpec : StepActionSpec
{
    /// <summary>The id of the population, such as moths.</summary>
    public required string Component { get; init; }

    /// <summary>How many of each trait die, one per trait in the population's order, each 0 or more, at least one above 0.</summary>
    public required IReadOnlyList<int> Counts { get; init; }
}
