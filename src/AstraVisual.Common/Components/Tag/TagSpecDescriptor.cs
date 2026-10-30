namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a tag is for and what its fields mean.
/// </summary>
public sealed class TagSpecDescriptor : SpecDescriptor<TagSpec>
{
    /// <summary>Describes the tag and gives an example.</summary>
    public TagSpecDescriptor()
    {
        Describe("A small pill with a word or two on it, filled in its colour, for a status, a version or a category. Default size 120 by 36. Put it just above or beside the thing it tags.");
        Field(tag => tag.Text, "The word or two on the tag, such as beta. At most 24 characters.");
        Example(new TagSpec { Id = "beta", At = new Point(520, 270), Text = "beta", Colour = Palette.Violet });
    }
}
