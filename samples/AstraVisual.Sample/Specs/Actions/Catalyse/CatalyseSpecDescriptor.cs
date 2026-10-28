namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a catalyse is for and what its fields mean.
/// </summary>
public sealed class CatalyseSpecDescriptor : SpecDescriptor<CatalyseSpec>
{
    /// <summary>Describes the catalyse and gives an example.</summary>
    public CatalyseSpecDescriptor()
    {
        Describe("Lowers the activation energy of a profile while the state plays: a dashed green path with a lower hump draws itself, the Ea arrow shrinks to it and the energy change arrow stays where it was. It lasts while the state plays. Only a profile.");
        Field(catalyse => catalyse.Component, "The id of the profile to catalyse.");
        Field(catalyse => catalyse.To, "The new barrier as a percent of the original, from 10 to 90; left out, 50.");
        Example(new CatalyseSpec { Component = "burning", To = 40 });
    }
}
