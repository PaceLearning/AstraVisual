namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a pen stroke is for and what its fields mean.
/// </summary>
public sealed class StrokeSpecDescriptor : SpecDescriptor<StrokeSpec>
{
    /// <summary>Describes the stroke and gives an example.</summary>
    public StrokeSpecDescriptor()
    {
        Describe("A freehand pen mark, such as a circle around something or an underline. It has no \"at\" or \"size\"; its points say where it goes.");
        Field(stroke => stroke.Points, "The points the mark passes through, in order, close enough together to look drawn; pressure goes from 0 to 1 and can be left out.");
        Example(new StrokeSpec { Id = "underline", Colour = Palette.Red, Points = [new StrokePoint(520, 420), new StrokePoint(620, 424), new StrokePoint(720, 418)] });
    }
}
