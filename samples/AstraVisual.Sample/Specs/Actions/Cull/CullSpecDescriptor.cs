namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a cull is for and what its fields mean.
/// </summary>
public sealed class CullSpecDescriptor : SpecDescriptor<CullSpec>
{
    /// <summary>Describes the cull and gives an example.</summary>
    public CullSpecDescriptor()
    {
        Describe("Takes some individuals of each trait out of a population while the state plays, for uneven survival: moths eaten by birds, bacteria killed by an antibiotic, plants killed by a frost. Over about a second and a half, one after another, each chosen dot gets a red peck mark, shrinks and leaves an empty dotted ring; the survivors stay, and the legend reads each trait's survivors as \"18 of 36\". The same board always culls the same scattered dots. When the state ends the rings go and the dots come back; a shift on the next state fills the rings with newborns. With a shift in the same state, the cull applies to the shifted mix. Only a population component.");
        Field(cull => cull.Component, "The id of the population.");
        Field(cull => cull.Counts, "How many of each trait die, one per trait in the population's order, each 0 or more, at least one above 0, such as [18, 1]. More than a trait has removes all of it; a missing count is 0.");
        Example(new CullSpec { Component = "moths", Counts = [18, 1] });
    }
}
