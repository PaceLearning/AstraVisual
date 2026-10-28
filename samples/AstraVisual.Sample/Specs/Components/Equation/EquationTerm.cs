namespace AstraVisual.Sample;

/// <summary>
/// One term of an equation: a formula with the coefficient in front of it.
/// </summary>
public sealed record EquationTerm
{
    /// <summary>The formula, such as CH4, (NH4)2SO4, SO4^2- or H2O(l). At most 20 characters.</summary>
    public required string Formula { get; init; }

    /// <summary>The number in front, from 1 to 20; without one, 1, which is never written.</summary>
    public int? Coefficient { get; init; }
}
