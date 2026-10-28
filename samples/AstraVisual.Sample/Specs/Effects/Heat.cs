namespace AstraVisual.Sample;

/// <summary>
/// Heats or cools a box of particles while its state plays, so they move faster or slower, and rearranges them into
/// another state of matter when it carries one.
/// </summary>
/// <param name="Level">How hot, from 0 (still) through 50 (the box's own motion) to 100 (about four times as lively).</param>
/// <param name="State">The state the particles rearrange to, or null to only change their motion.</param>
public sealed record Heat(int Level, ParticleState? State) : Effect;
