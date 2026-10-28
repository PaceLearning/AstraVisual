namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a count is for and what its fields mean.
/// </summary>
public sealed class CountSpecDescriptor : SpecDescriptor<CountSpec>
{
    /// <summary>Describes the count and gives an example.</summary>
    public CountSpecDescriptor()
    {
        Describe("Counts a counter up or down to a number over a second when the state starts, and shows that number while the state plays. A counter, an atom (its electrons) or a crowd (how many are drawn).");
        Field(count => count.Component, "The id of the counter, atom or crowd to count.");
        Field(count => count.Value, "The number to count to.");
        Example(new CountSpec { Component = "disk", Value = 0.1 });
    }
}
