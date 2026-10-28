namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a strike is for and what its fields mean.
/// </summary>
public sealed class StrikeSpecDescriptor : SpecDescriptor<StrikeSpec>
{
    /// <summary>Describes the strike and gives an example.</summary>
    public StrikeSpecDescriptor()
    {
        Describe("Crosses components out with two red strokes drawn across them while the state plays, for something wrong, gone or not to do. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(strike => strike.Components, "The ids of the components to cross out, at least one.");
        Example(new StrikeSpec { Components = ["old-server"] });
    }
}
