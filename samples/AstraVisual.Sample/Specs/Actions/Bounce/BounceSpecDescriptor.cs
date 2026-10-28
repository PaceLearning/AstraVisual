namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a bounce is for and what its fields mean.
/// </summary>
public sealed class BounceSpecDescriptor : SpecDescriptor<BounceSpec>
{
    /// <summary>Describes the bounce and gives an example.</summary>
    public BounceSpecDescriptor()
    {
        Describe("Bounces components up and down once when the state starts: something happy, something that just happened. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(bounce => bounce.Components, "The ids of the components to bounce, at least one.");
        Example(new BounceSpec { Components = ["cache"] });
    }
}
