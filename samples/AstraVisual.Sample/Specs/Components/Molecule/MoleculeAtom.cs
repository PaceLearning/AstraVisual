namespace AstraVisual.Sample;

/// <summary>
/// One atom of a molecule: its element and where it sits in the drawing, with an optional charge and lone pairs.
/// </summary>
public sealed record MoleculeAtom
{
    /// <summary>The element symbol, such as C or Cl: a capital letter with an optional lowercase one.</summary>
    public required string Element { get; init; }

    /// <summary>How far across the drawing the atom sits, from 0 to 100.</summary>
    public required double X { get; init; }

    /// <summary>How far down the drawing the atom sits, from 0 to 100.</summary>
    public required double Y { get; init; }

    /// <summary>The charge shown at the atom's top right, such as +, - or 2+. At most 3 characters.</summary>
    public string? Charge { get; init; }

    /// <summary>How many pairs of dots sit just outside the atom, from 0 to 4; without one, none.</summary>
    public int? Lonepairs { get; init; }
}
