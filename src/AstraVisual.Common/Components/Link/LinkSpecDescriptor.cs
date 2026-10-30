namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a link is for and what its fields mean.
/// </summary>
public sealed class LinkSpecDescriptor : SpecDescriptor<LinkSpec>
{
    /// <summary>Describes the link and gives an example.</summary>
    public LinkSpecDescriptor()
    {
        Describe("A line with an arrowhead at both ends, for two things that talk to each other both ways. It has no \"at\" or \"size\"; its ends say where it goes.");
        Field(link => link.From, "One end: a component id, such as \"app\", or a place.");
        Field(link => link.To, "The other end: a component id, such as \"cache\", or a place.");
        Field(link => link.Label, "A word or two sitting on the middle of the link, such as syncs.");
        Field(link => link.Via, "A place the link bends through; without one, the link is straight.");
        Example(new LinkSpec { Id = "syncs", From = new Anchor.OnComponent("primary"), To = new Anchor.OnComponent("replica"), Label = "syncs", Colour = Palette.Teal });
    }
}
