namespace AstraVisual.Sample;

/// <summary>
/// Changes the mix of a population to new counts per trait while its state plays, the dots recolouring in place, so a
/// learner sees individuals turn over rather than a chart redraw. Only a population component reacts.
/// </summary>
/// <param name="Counts">The new count of each trait, in the population's trait order.</param>
public sealed record ShiftTo(IReadOnlyList<int> Counts) : Effect;
