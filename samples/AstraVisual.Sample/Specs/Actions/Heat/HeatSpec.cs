namespace AstraVisual.Sample;

/// <summary>
/// Heats or cools a box of particles or a lattice while the state plays, with an optional change of state, so the
/// learner sees motion rise and the arrangement break.
/// </summary>
public sealed record HeatSpec : StepActionSpec
{
    /// <summary>The id of the box of particles or the lattice to heat, such as ice.</summary>
    public required string Component { get; init; }

    /// <summary>How hot, from 0 (cold and still) through 50 (the box's own motion) to 100 (hot).</summary>
    public required int Level { get; init; }

    /// <summary>The state the particles rearrange to: solid, liquid or gas; without one, they only move faster or slower.</summary>
    public ParticleState? State { get; init; }
}
