namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a fill is for and what its fields mean.
/// </summary>
public sealed class FillSpecDescriptor : SpecDescriptor<FillSpec>
{
    /// <summary>Describes the fill and gives an example.</summary>
    public FillSpecDescriptor()
    {
        Describe("Slides a progress bar to a value, from 0 to 100, while the state plays; it slides back when the state ends. Only a progress bar.");
        Field(fill => fill.Component, "The id of the progress bar to fill.");
        Field(fill => fill.Value, "How full the bar gets, from 0 to 100.");
        Example(new FillSpec { Component = "hits", Value = 92 });
    }
}
