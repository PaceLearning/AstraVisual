namespace AstraVisual.Sample;

/// <summary>
/// The Bohr picture of one atom: a nucleus with its proton and neutron counts and electrons on shells, which a state can
/// count to another number, or give and take in a transfer, to make an ion.
/// </summary>
public sealed record AtomSpec : ComponentSpec
{
    /// <summary>The size an atom takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(220, 220);

    /// <summary>The element symbol, such as Na: a capital letter with an optional lowercase one.</summary>
    public required string Element { get; init; }

    /// <summary>How many protons, from 1 to 20, the elements whose shells fill 2, 8, 8, 2.</summary>
    public required int Protons { get; init; }

    /// <summary>How many neutrons, from 0 to 30; without one, the nucleus shows protons only.</summary>
    public int? Neutrons { get; init; }

    /// <summary>How many electrons, from 0 to 20; without one, as many as protons.</summary>
    public int? Electrons { get; init; }

    /// <summary>Whether the atom's electrons are drawn as small crosses in its colour instead of dots, for dot and cross pictures.</summary>
    public bool Cross { get; init; }

    /// <summary>A name under the drawing, such as sodium. At most 40 characters.</summary>
    public string? Label { get; init; }
}
