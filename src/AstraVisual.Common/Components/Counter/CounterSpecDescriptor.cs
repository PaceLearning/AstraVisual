namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a counter is for and what its fields mean.
/// </summary>
public sealed class CounterSpecDescriptor : SpecDescriptor<CounterSpec>
{
    /// <summary>Describes the counter and gives an example.</summary>
    public CounterSpecDescriptor()
    {
        Describe("One big number with its unit beside it and a label under it, for a measurement worth staring at. Default size 180 by 120. A state can count it up or down to another number.");
        Field(counter => counter.Value, "The number shown. Whole numbers show without decimals.");
        Field(counter => counter.Unit, "The unit after the number, such as ms. At most 12 characters.");
        Field(counter => counter.Label, "What the number is, under it, such as disk read. At most 40 characters.");
        Example(new CounterSpec { Id = "disk", At = new Point(1100, 500), Value = 10, Unit = "ms", Label = "a disk read", Colour = Palette.Red });
    }
}
