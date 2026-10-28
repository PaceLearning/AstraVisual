namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a blink is for and what its fields mean.
/// </summary>
public sealed class BlinkSpecDescriptor : SpecDescriptor<BlinkSpec>
{
    /// <summary>Describes the blink and gives an example.</summary>
    public BlinkSpecDescriptor()
    {
        Describe("Blinks components' words on and off while the state plays, like a warning light. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(blink => blink.Components, "The ids of the components to blink, at least one.");
        Example(new BlinkSpec { Components = ["alarm"] });
    }
}
