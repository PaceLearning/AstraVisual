namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a bar chart is for and what its fields mean.
/// </summary>
public sealed class BarsSpecDescriptor : SpecDescriptor<BarsSpec>
{
    /// <summary>Describes the bar chart and gives an example.</summary>
    public BarsSpecDescriptor()
    {
        Describe("A small bar chart, one bar per label as tall as its value, in its colour, to compare a few numbers at a glance. Default size 300 by 200. A state can pick bars out of it by position, counting from 1.");
        Field(bars => bars.Labels, "The name under each bar, in order. At most 8, each at most 16 characters.");
        Field(bars => bars.Values, "The height of each bar, one per label, 0 or more; the value shows above the bar.");
        Field(bars => bars.Max, "The value a full-height bar stands for; without one, the biggest value.");
        Field(bars => bars.Title, "A name above the chart, such as read time in ms. At most 40 characters.");
        Example(new BarsSpec { Id = "reads", At = new Point(60, 1100), Title = "read time, ms", Labels = ["memory", "ssd", "disk"], Values = [0.1, 0.5, 10], Colour = Palette.Blue });
    }
}
