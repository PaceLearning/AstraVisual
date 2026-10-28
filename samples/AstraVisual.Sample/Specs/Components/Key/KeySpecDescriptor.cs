namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a key is for and what its fields mean.
/// </summary>
public sealed class KeySpecDescriptor : SpecDescriptor<KeySpec>
{
    /// <summary>Describes the key and gives an example.</summary>
    public KeySpecDescriptor()
    {
        Describe("Keyboard keys drawn as keycaps, for a shortcut someone presses, such as Ctrl+S. Default size 160 by 56; make it wider for more keys.");
        Field(key => key.Keys, "The keys joined with +, such as Ctrl+Shift+P; each is drawn as its own keycap. At most 40 characters.");
        Example(new KeySpec { Id = "save", At = new Point(60, 400), Keys = "Ctrl+S" });
    }
}
