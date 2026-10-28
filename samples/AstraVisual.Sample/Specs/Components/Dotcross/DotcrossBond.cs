namespace AstraVisual.Sample;

/// <summary>
/// One covalent bond of a dot and cross diagram: one to three shared pairs between two atoms, each pair one electron
/// from each atom.
/// </summary>
public sealed record DotcrossBond
{
    /// <summary>The first atom, counting the diagram's atoms from 1.</summary>
    public required int From { get; init; }

    /// <summary>The second atom, counting the diagram's atoms from 1.</summary>
    public required int To { get; init; }

    /// <summary>How many shared pairs, from 1 to 3; without one, 1.</summary>
    public int? Order { get; init; }
}
