namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a heat is for and what its fields mean.
/// </summary>
public sealed class HeatSpecDescriptor : SpecDescriptor<HeatSpec>
{
    /// <summary>Describes the heat and gives an example.</summary>
    public HeatSpecDescriptor()
    {
        Describe("Heats or cools a box of particles or a lattice while the state plays: the motion rises or falls with the level and a thermometer shows at the right edge; with a state, the particles rearrange into it over a moment, so a lattice breaks into a liquid or a liquid spreads into a gas. On a lattice the level only makes the ions jiggle in place (0 still, 50 about 1 to 2 px, 100 about 6 px) unless a state is given. It lasts while its board state plays. Only a box of particles or a lattice.");
        Field(heat => heat.Component, "The id of the box of particles or the lattice to heat.");
        Field(heat => heat.Level, "How hot, from 0 to 100: 0 is cold and still, 50 is the box's own motion, 100 is hot, about four times as lively.");
        Field(heat => heat.State, "The state the particles rearrange to: solid, liquid or gas. Left out, the particles only move faster or slower.");
        Example(new HeatSpec { Component = "ice", Level = 80, State = ParticleState.Liquid });
    }
}
