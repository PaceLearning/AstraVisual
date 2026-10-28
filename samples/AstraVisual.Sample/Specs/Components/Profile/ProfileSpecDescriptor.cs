namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a profile is for and what its fields mean.
/// </summary>
public sealed class ProfileSpecDescriptor : SpecDescriptor<ProfileSpec>
{
    /// <summary>Describes the profile and gives an example.</summary>
    public ProfileSpecDescriptor()
    {
        Describe("The energy picture of a reaction: an energy against progress axis with the reactants on a left ledge, the products on a right ledge, one smooth hump between them in its colour, dashed guide lines from each ledge, an arrow labelled Ea from the reactants up to the hump and an arrow labelled with the sign of the energy change between the ledges at the right. Default size 360 by 260; the label sits under the axes. A state can pick its parts by position: 1 the reactants ledge, 2 the hump, 3 the products ledge, 4 the Ea arrow, 5 the energy change arrow. A state can catalyse it: a dashed green path with a lower hump draws itself, the Ea arrow shrinks to it and the energy change arrow stays, which is the teaching point.");
        Field(profile => profile.Reactants, "The label above the left ledge, such as CH4 + 2 O2. At most 20 characters.");
        Field(profile => profile.Products, "The label above the right ledge, such as CO2 + 2 H2O. At most 20 characters.");
        Field(profile => profile.Delta, "Where the products sit relative to the reactants, from -100 to 100 as a percent of the plot height; negative is exothermic (products lower), positive endothermic.");
        Field(profile => profile.Barrier, "How high the hump rises above the reactants, from 10 to 100 as a percent of the plot height, above the delta when that is positive.");
        Field(profile => profile.Label, "A name under the axes, such as exothermic. At most 40 characters.");
        Example(new ProfileSpec { Id = "burning", At = new Point(700, 120), Reactants = "CH4 + 2 O2", Products = "CO2 + 2 H2O", Delta = -60, Barrier = 35, Label = "exothermic", Colour = Palette.Red });
    }
}
