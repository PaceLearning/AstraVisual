namespace AstraVisual.Sample;

/// <summary>
/// Takes some individuals of each trait out of a population while its state plays: each one is pecked, shrinks and
/// leaves an empty ring, so the learner sees who died and that the survivors are what is left. Only a population
/// component reacts.
/// </summary>
/// <param name="Counts">How many of each trait die, in the population's trait order.</param>
public sealed record Cull(IReadOnlyList<int> Counts) : Effect;
