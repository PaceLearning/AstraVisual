namespace AstraVisual.Sample;

/// <summary>
/// The symbol picture of a reaction: reactants, an arrow and products in a row, with coefficients a state can set and an
/// optional tally of atoms per element under each side that goes green when the two sides agree.
/// </summary>
public sealed record EquationSpec : ComponentSpec
{
    /// <summary>The size an equation takes when it gives none, in board units; 200 tall suits one with a tally.</summary>
    public static readonly Size DefaultSize = new(700, 120);

    /// <summary>The terms on the left of the arrow, 1 to 6.</summary>
    public required IReadOnlyList<EquationTerm> Reactants { get; init; }

    /// <summary>The terms on the right of the arrow, 1 to 6.</summary>
    public required IReadOnlyList<EquationTerm> Products { get; init; }

    /// <summary>Whether the arrow is two half arrows, for a reaction that goes both ways.</summary>
    public bool Reversible { get; init; }

    /// <summary>Whether the count of atoms per element on each side shows under the row.</summary>
    public bool Tally { get; init; }

    /// <summary>A name under the equation, such as combustion. At most 40 characters.</summary>
    public string? Label { get; init; }
}
