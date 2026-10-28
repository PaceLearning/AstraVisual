namespace AstraVisual.Sample;

/// <summary>
/// One bond of a molecule: a stick between two atoms, single, double or triple, flat, wedged or dashed.
/// </summary>
public sealed record MoleculeBond
{
    /// <summary>The atom the bond starts at, counting the molecule's atoms from 1.</summary>
    public required int From { get; init; }

    /// <summary>The atom the bond ends at, counting the molecule's atoms from 1.</summary>
    public required int To { get; init; }

    /// <summary>How many sticks, from 1 to 3; without one, 1.</summary>
    public int? Order { get; init; }

    /// <summary>How the bond is drawn; without one, plain.</summary>
    public BondStyle? Style { get; init; }
}
