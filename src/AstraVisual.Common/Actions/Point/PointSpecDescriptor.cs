namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a pointer is for and what its fields mean.
/// </summary>
public sealed class PointSpecDescriptor : SpecDescriptor<PointSpec>
{
    /// <summary>Describes the pointer and gives an example.</summary>
    public PointSpecDescriptor()
    {
        Describe("A hand pointing right at a component from its left while its state plays, with a word or two beside it, for look here. It nods toward the component.");
        Field(point => point.At, "The component the hand points at, such as \"cache\", or a place it points from.");
        Field(point => point.Text, "A word or two beside the hand, such as start here. At most 40 characters.");
        Example(new PointSpec { At = new Anchor.OnComponent("cache"), Text = "start here" });
    }
}
