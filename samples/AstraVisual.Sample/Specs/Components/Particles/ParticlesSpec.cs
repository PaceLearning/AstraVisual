namespace AstraVisual.Sample;

/// <summary>
/// The kinetic picture: a box of particles whose arrangement and motion show the state of matter, and that a state can
/// heat, cool or melt.
/// </summary>
public sealed record ParticlesSpec : ComponentSpec
{
    /// <summary>The size a box of particles takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 200);

    /// <summary>How the particles are arranged and move: solid, liquid or gas.</summary>
    public required ParticleState State { get; init; }

    /// <summary>How many particles, from 4 to 60.</summary>
    public required int Count { get; init; }

    /// <summary>The percent of particles drawn in the second colour, from 0 to 100; without one, none.</summary>
    public int? Share { get; init; }

    /// <summary>The second colour, for that share; without one, gray.</summary>
    public Palette? Other { get; init; }

    /// <summary>What each particle looks like: a dot, or a molecule of three touching circles; without one, a dot.</summary>
    public ParticleShape? Shape { get; init; }

    /// <summary>Whether faint dashed ticks join neighbouring particles in a solid or liquid, the weak pulls between them.</summary>
    public bool Forces { get; init; }

    /// <summary>A name under the box, such as ice at -10 C. At most 40 characters.</summary>
    public string? Label { get; init; }
}
