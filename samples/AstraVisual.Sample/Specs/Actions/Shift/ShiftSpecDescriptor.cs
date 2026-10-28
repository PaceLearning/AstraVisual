namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a shift is for and what its fields mean.
/// </summary>
public sealed class ShiftSpecDescriptor : SpecDescriptor<ShiftSpec>
{
    /// <summary>Describes the shift and gives an example.</summary>
    public ShiftSpecDescriptor()
    {
        Describe("Changes the mix of a population to new counts per trait while the state plays: the dots recolour in place over about a second, so the learner sees individuals turn over rather than a chart redraw. It starts from the mix shown on the state before, so on consecutive states a shift continues from the last generation and a restated shift holds still; rings left by a cull on the state before fill with newborns. A state without a shift shows the population's own counts again, so restate the last shift on every later state that should keep the mix. Only a population component.");
        Field(shift => shift.Component, "The id of the population that shifts.");
        Field(shift => shift.Counts, "The new count of each trait, one per trait in the population's order, each 0 or more, adding up to 1 to 100. A trait left out keeps its old count.");
        Example(new ShiftSpec { Component = "moths", Counts = [40, 60] });
    }
}
