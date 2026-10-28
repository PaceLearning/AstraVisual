namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a popup is for and what its fields mean.
/// </summary>
public sealed class PopupSpecDescriptor : SpecDescriptor<PopupSpec>
{
    /// <summary>Describes the popup and gives an example.</summary>
    public PopupSpecDescriptor()
    {
        Describe("A short note that shows beside a component, or at a place, while its state plays. It fits its text, up to 240 units wide.");
        Field(popup => popup.At, "Where the popup shows: beside a component, such as \"cache\", or at a place.");
        Field(popup => popup.Text, "What the popup says. At most 120 characters.");
        Example(new PopupSpec { At = new Anchor.OnComponent("cache"), Text = "Memory answers in under a millisecond." });
    }
}
