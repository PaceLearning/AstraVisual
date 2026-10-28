namespace AstraVisual.Sample;

/// <summary>
/// A giant ionic structure: a grid of positive and negative ions alternating like a chessboard, so the learner sees
/// that there is no pair inside salt and that every ion is held by all its neighbours. A state can pick one ion to show
/// the pulls on it, and heat the lattice to shake or melt it.
/// </summary>
public sealed record LatticeSpec : ComponentSpec
{
    /// <summary>The size a lattice takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(300, 200);

    /// <summary>The positive ion in formula notation, such as Na^+ or Mg^2+. At most 8 characters.</summary>
    public required string Cation { get; init; }

    /// <summary>The negative ion in formula notation, such as Cl^- or O^2-. At most 8 characters.</summary>
    public required string Anion { get; init; }

    /// <summary>How many rows of ions, from 2 to 8.</summary>
    public required int Rows { get; init; }

    /// <summary>How many columns of ions, from 2 to 10.</summary>
    public required int Columns { get; init; }

    /// <summary>The colour of the anions; without one, green. The cations take the component's colour.</summary>
    public Palette? Other { get; init; }

    /// <summary>A name under the grid, such as salt, a giant lattice. At most 40 characters.</summary>
    public string? Label { get; init; }
}
