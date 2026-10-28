namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a crowd is for and what its fields mean.
/// </summary>
public sealed class CrowdSpecDescriptor : SpecDescriptor<CrowdSpec>
{
    /// <summary>Describes the crowd and gives an example.</summary>
    public CrowdSpecDescriptor()
    {
        Describe("A crowd of small things of one kind, in its colour, scattered in a box and drifting gently: oxygen molecules, sodium ions, glucose, blood cells, carbon atoms. A count of 1 is a single molecule, centred in its box. Default size 160 by 100; a single one fits 50 by 50. A state can count it to another number (the crowd thins or fills in) and can move it, both at once if wanted, so a gradient evens out or a molecule crosses a membrane.");
        Field(crowd => crowd.Count, "How many are drawn, from 1 to 40.");
        Field(crowd => crowd.Shape, "What each one looks like: dot (a filled circle), ion (a circle with the charge written in it) or molecule (three touching circles). Without one, dot.");
        Field(crowd => crowd.Charge, "The charge written inside an ion, such as +, - or 2+. At most 3 characters.");
        Field(crowd => crowd.Label, "A name under the crowd, such as oxygen. At most 24 characters.");
        Field(crowd => crowd.Still, "true to turn the idle drift off.");
        Example(new CrowdSpec { Id = "o2out", At = new Point(240, 100), Size = new Size(240, 110), Count = 12, Label = "oxygen", Colour = Palette.Red });
    }
}
