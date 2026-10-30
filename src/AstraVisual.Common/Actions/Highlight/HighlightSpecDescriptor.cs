namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a highlight is for and what its fields mean.
/// </summary>
public sealed class HighlightSpecDescriptor : SpecDescriptor<HighlightSpec>
{
    /// <summary>Describes the highlight and gives an example.</summary>
    public HighlightSpecDescriptor()
    {
        Describe("Emphasizes components while its state plays, drawing them in the accent colour.");
        Field(highlight => highlight.Components, "The ids of the components to emphasize, at least one, such as [\"cache\"].");
        Example(new HighlightSpec { Components = ["cache"] });
    }
}
