namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a frame is for and what its fields mean.
/// </summary>
public sealed class FrameSpecDescriptor : SpecDescriptor<FrameSpec>
{
    /// <summary>Describes the frame and gives an example.</summary>
    public FrameSpecDescriptor()
    {
        Describe("A big box drawn around other components to group them, with a name in its corner, such as Backend around the servers. Give it an \"at\" and \"size\" that hold the components inside with some room, and list it before them so they are drawn on top. Default size 400 by 300.");
        Field(frame => frame.Label, "The name in the top left corner, such as Backend. At most 40 characters.");
        Example(new FrameSpec { Id = "backend", At = new Point(480, 240), Size = new Size(780, 260), Label = "Backend", Colour = Palette.Gray });
    }
}
