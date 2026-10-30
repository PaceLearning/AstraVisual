namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a line is for and what its fields mean.
/// </summary>
public sealed class LineSpecDescriptor : SpecDescriptor<LineSpec>
{
    /// <summary>Describes the line and gives an example.</summary>
    public LineSpecDescriptor()
    {
        Describe("A plain line between two things with no arrowhead, for things that are joined without one leading to the other. It has no \"at\" or \"size\"; its ends say where it goes. Use an arrow when one thing leads to the other, and a link when both do.");
        Field(line => line.From, "Where the line starts: a component id, such as \"app\", or a place.");
        Field(line => line.To, "Where the line ends: a component id, such as \"cache\", or a place.");
        Field(line => line.Label, "A word or two sitting on the middle of the line, such as same host.");
        Field(line => line.Via, "A place the line bends through; without one, the line is straight.");
        Example(new LineSpec { Id = "same-host", From = new Anchor.OnComponent("app"), To = new Anchor.OnComponent("cache"), Label = "same host", Colour = Palette.Gray });
    }
}
