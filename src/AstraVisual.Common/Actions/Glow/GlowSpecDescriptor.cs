namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a glow is for and what its fields mean.
/// </summary>
public sealed class GlowSpecDescriptor : SpecDescriptor<GlowSpec>
{
    /// <summary>Describes the glow and gives an example.</summary>
    public GlowSpecDescriptor()
    {
        Describe("Surrounds components with a soft glow in a colour while the state plays: green for good, red for trouble, any colour to mean something. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(glow => glow.Components, "The ids of the components to glow, at least one.");
        Field(glow => glow.Colour, "The colour of the glow, such as green.");
        Example(new GlowSpec { Components = ["cache"], Colour = Palette.Green });
    }
}
