namespace AstraVisual.Sample;

/// <summary>
/// The particle picture of a compound: atoms as coloured circles with their symbol, bonds as sticks between them, with
/// lone pairs, charges, wedge and dash bonds for shape, and a skeletal mode for organic chains.
/// </summary>
public sealed record MoleculeSpec : ComponentSpec
{
    /// <summary>The size a molecule takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 200);

    /// <summary>The atoms, 1 to 30, each placed as a percent of the box.</summary>
    public required IReadOnlyList<MoleculeAtom> Atoms { get; init; }

    /// <summary>The bonds between atoms, at most 40; without any, the atoms stand alone.</summary>
    public IReadOnlyList<MoleculeBond>? Bonds { get; init; }

    /// <summary>Whether carbons are bare vertices and hydrogens on carbon are hidden, the way organic chains are drawn.</summary>
    public bool Skeletal { get; init; }

    /// <summary>A name under the drawing, such as water, bent. At most 40 characters.</summary>
    public string? Label { get; init; }
}
