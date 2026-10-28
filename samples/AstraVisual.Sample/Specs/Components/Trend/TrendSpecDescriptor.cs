namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a trend is for and what its fields mean.
/// </summary>
public sealed class TrendSpecDescriptor : SpecDescriptor<TrendSpec>
{
    /// <summary>Describes the trend and gives an example.</summary>
    public TrendSpecDescriptor()
    {
        Describe("A quantity over time as a line on hand drawn axes, revealed point by point by states: evolution, population growth, a predator and prey cycle, the spread of resistance. Gridlines at a quarter, half and three quarters of the max carry their values on the left; the labels sit along the bottom. Shown points are dots in its colour joined left to right, with the value and unit written above the last shown one; hidden points draw nothing but keep their label, so the learner sees how far there is to go. Default size 480 by 260; give about 40 units of width per label. A state can pick points by position, counting from 1 at the left: picked points show, newly shown ones drawing in from the left, so pick [1, 2], then [1, 2, 3, 4, 5, 6] to reveal it progressively. Nothing shows until a pick, unless filled is true; then every point shows and a pick brightens the picked ones and dims the rest. Emphasized, the line turns the accent colour.");
        Field(trend => trend.Labels, "The points along the bottom, such as generation numbers or years: 2 to 12, each at most 8 characters.");
        Field(trend => trend.Values, "The value at each point, one per label, each from 0 to max.");
        Field(trend => trend.Max, "The value at the top of the axis, above 0, such as 100 for a percentage; without one, the largest value.");
        Field(trend => trend.Unit, "Written after the values, such as \"%\". At most 6 characters.");
        Field(trend => trend.Title, "A name above the chart, such as dark moths in the wood. At most 40 characters.");
        Field(trend => trend.Filled, "true to show every point from the start, so a pick brightens the picked points and dims the rest.");
        Field(trend => trend.Events, "Up to 3 events that turned the line, each { \"at\": a point from 1 to the number of labels, \"text\": at most 24 characters }: a dashed upright mark at that point with its text at the top, shown once that point is shown.");
        Example(new TrendSpec { Id = "share", At = new Point(740, 440), Size = new Size(520, 270), Title = "dark moths in the model wood", Labels = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10"], Values = [10, 15, 30, 55, 80, 90, 90, 75, 55, 35], Max = 100, Unit = "%", Events = [new TrendEvent { At = 7, Text = "clean air" }], Colour = Palette.Violet });
    }
}
