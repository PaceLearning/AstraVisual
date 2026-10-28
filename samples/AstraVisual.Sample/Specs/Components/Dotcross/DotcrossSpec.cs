namespace AstraVisual.Sample;

/// <summary>
/// The dot and cross picture of covalent bonding: each atom's outer shell as a circle, bonded circles overlapping, and
/// the shared pairs in the overlap with one electron of each pair from each atom.
/// </summary>
public sealed record DotcrossSpec : ComponentSpec
{
    /// <summary>The size a dot and cross diagram takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 220);

    /// <summary>The atoms, 1 to 8, each placed as a percent of the box.</summary>
    public required IReadOnlyList<DotcrossAtom> Atoms { get; init; }

    /// <summary>The bonds between atoms, at most 12; without any, the atoms stand alone.</summary>
    public IReadOnlyList<DotcrossBond>? Bonds { get; init; }

    /// <summary>A name under the drawing, such as methane, dot and cross. At most 40 characters.</summary>
    public string? Label { get; init; }
}
