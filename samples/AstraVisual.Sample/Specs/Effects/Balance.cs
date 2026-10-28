namespace AstraVisual.Sample;

/// <summary>
/// Sets the coefficients of an equation when its step starts, one per term counting reactants then products, so the
/// learner watches a number change and the tally recount. The equation keeps them after the step ends until another
/// balance arrives.
/// </summary>
/// <param name="Coefficients">The new coefficient of each term in order; a missing one leaves that term as it is.</param>
public sealed record Balance(IReadOnlyList<int> Coefficients) : Effect;
