namespace AstraVisual.Sample;

/// <summary>
/// Sets the coefficients of an equation when the state starts, one per term counting reactants then products, so the
/// learner watches a number change and the tally recount.
/// </summary>
public sealed record BalanceSpec : StepActionSpec
{
    /// <summary>The id of the equation to balance, such as burn.</summary>
    public required string Component { get; init; }

    /// <summary>The new coefficient of each term in order, reactants then products, 1 to 12 of them, each 1 to 20.</summary>
    public required IReadOnlyList<int> Coefficients { get; init; }
}
