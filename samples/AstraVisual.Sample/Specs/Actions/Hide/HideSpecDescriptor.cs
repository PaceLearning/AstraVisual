namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a hide is for and what its fields mean.
/// </summary>
public sealed class HideSpecDescriptor : SpecDescriptor<HideSpec>
{
    /// <summary>Describes the hide and gives an example.</summary>
    public HideSpecDescriptor()
    {
        Describe("Hides components' words while the state plays, for something that isn't there yet or is already gone; a component that should appear in the fifth state is hidden in the four before it. Only the words hide: use it on components without an outline (text, tag, icon, sticker, person, note, array, stack and the like), since the outline the board draws stays.");
        Field(hide => hide.Components, "The ids of the components to hide, at least one.");
        Example(new HideSpec { Components = ["newnode"] });
    }
}
