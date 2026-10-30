namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a caption is for and what its fields mean.
/// </summary>
public sealed class CaptionSpecDescriptor : SpecDescriptor<CaptionSpec>
{
    /// <summary>Describes the caption and gives an example.</summary>
    public CaptionSpecDescriptor()
    {
        Describe("A line of words that shows under a component, or at a place, while its state plays, like a subtitle. It fits its text, up to 280 units wide. A popup goes to the right; a caption goes below.");
        Field(caption => caption.At, "Where the caption shows: under a component, such as \"cache\", or at a place.");
        Field(caption => caption.Text, "What the caption says. At most 160 characters.");
        Example(new CaptionSpec { At = new Anchor.OnComponent("database"), Text = "Only asked on a miss." });
    }
}
