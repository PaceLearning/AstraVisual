namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a progress bar is for and what its fields mean.
/// </summary>
public sealed class ProgressSpecDescriptor : SpecDescriptor<ProgressSpec>
{
    /// <summary>Describes the progress bar and gives an example.</summary>
    public ProgressSpecDescriptor()
    {
        Describe("A bar filled part of the way, from 0 to 100, in its colour, with a label above it and the percentage at its end: how full, how far or how likely. Default size 260 by 56. A state can fill it to another value.");
        Field(progress => progress.Value, "How full the bar is, from 0 to 100.");
        Field(progress => progress.Label, "What the bar measures, above it, such as cache hits. At most 40 characters.");
        Example(new ProgressSpec { Id = "hits", At = new Point(520, 180), Value = 92, Label = "cache hits", Colour = Palette.Green });
    }
}
