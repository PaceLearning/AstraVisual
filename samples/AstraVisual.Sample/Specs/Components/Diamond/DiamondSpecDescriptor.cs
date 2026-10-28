namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a diamond is for and what its fields mean.
/// </summary>
public sealed class DiamondSpecDescriptor : SpecDescriptor<DiamondSpec>
{
    /// <summary>Describes the diamond and gives an example.</summary>
    public DiamondSpecDescriptor()
    {
        Describe("A diamond with a question in it, where a flow splits: arrows labelled yes and no go out of it. Default size 200 by 120. Lines meet its corners.");
        Field(diamond => diamond.Label, "The question, such as In cache?. At most 40 characters.");
        Example(new DiamondSpec { Id = "cached", At = new Point(400, 200), Label = "In cache?", Colour = Palette.Orange });
    }
}
