namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what an appear is for and what its fields mean.
/// </summary>
public sealed class AppearSpecDescriptor : SpecDescriptor<AppearSpec>
{
    /// <summary>Describes the appear and gives an example.</summary>
    public AppearSpecDescriptor()
    {
        Describe("Pops components' words in from nothing when the state starts, as if they just arrived; their outline is already there. Pair it with a camera on them. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(appear => appear.Components, "The ids of the components to pop in, at least one.");
        Example(new AppearSpec { Components = ["cache"] });
    }
}
