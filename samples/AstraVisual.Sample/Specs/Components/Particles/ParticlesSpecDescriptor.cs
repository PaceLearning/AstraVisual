namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a box of particles is for and what its fields mean.
/// </summary>
public sealed class ParticlesSpecDescriptor : SpecDescriptor<ParticlesSpec>
{
    /// <summary>Describes the particles and gives an example.</summary>
    public ParticlesSpecDescriptor()
    {
        Describe("The kinetic picture: a box the board sketches, full of particles in its colour whose arrangement and motion show the state of matter. A solid is a lattice that jiggles in place, a liquid is packed under a surface line in the lower two thirds and drifts, a gas is spread through the box flying straight and bouncing off the walls. Default size 240 by 200; the label sits under the particles. A state can heat it: the motion rises or falls with the level, a thermometer shows at the right edge, and with a state the particles rearrange into that state over a moment, so a lattice breaks into a liquid and a liquid spreads into a gas. The heat lasts while its board state plays; the box goes back to its own state of matter and motion when the board moves on. With forces, faint dashed ticks join each particle to its nearest neighbours in a solid or liquid, the weak pulls between particles; under a heat they fade as the level rises and are gone in a gas.");
        Field(particles => particles.State, "How the particles are arranged and move: solid, liquid or gas.");
        Field(particles => particles.Count, "How many particles, from 4 to 60.");
        Field(particles => particles.Share, "The percent of particles drawn in the second colour, from 0 to 100, scattered through the box; left out, none. For a mix of two species, or the split part of a weak acid.");
        Field(particles => particles.Other, "The second colour, for that share; left out, gray.");
        Field(particles => particles.Shape, "What each particle looks like: dot (a filled circle) or molecule (a small cluster of three touching circles, for a molecular substance such as methane or water, so a gas is seen to be whole molecules); dot when left out.");
        Field(particles => particles.Forces, "true to join each particle to its nearest neighbours with faint dashed ticks in a solid or liquid, the weak pulls between particles that heating breaks; false when left out.");
        Field(particles => particles.Label, "A name under the box, such as ice at -10 C. At most 40 characters.");
        Example(new ParticlesSpec { Id = "ice", At = new Point(100, 200), State = ParticleState.Solid, Count = 36, Label = "ice at -10 C", Colour = Palette.Blue });
    }
}
