namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a spin is for and what its fields mean.
/// </summary>
public sealed class SpinSpecDescriptor : SpecDescriptor<SpinSpec>
{
    /// <summary>Describes the spin and gives an example.</summary>
    public SpinSpecDescriptor()
    {
        Describe("Turns icons and stickers round and round while the state plays, like a gear working or something loading. Only an icon or a sticker.");
        Field(spin => spin.Components, "The ids of the icons or stickers to spin, at least one.");
        Example(new SpinSpec { Components = ["worker"] });
    }
}
