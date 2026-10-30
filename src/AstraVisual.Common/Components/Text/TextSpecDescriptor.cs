namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a text is for and what its fields mean.
/// </summary>
public sealed class TextSpecDescriptor : SpecDescriptor<TextSpec>
{
    /// <summary>Describes the text and gives an example.</summary>
    public TextSpecDescriptor()
    {
        Describe("Words written straight on the board with nothing around them: a heading, a label or a line of explanation. Default size 240 by 60; give a bigger box for more words. Its colour colours the words.");
        Field(text => text.Text, "The words, with line breaks if they need them. At most 300 characters.");
        Field(text => text.Scale, "How big the words are; without one, medium. Use huge for a board's heading.");
        Field(text => text.Align, "Which way the words line up in their box; without one, centred.");
        Example(new TextSpec { Id = "heading", At = new Point(40, 20), Size = new Size(500, 70), Text = "How caching works", Scale = TextScale.Huge, Align = TextAlign.Left });
    }
}
