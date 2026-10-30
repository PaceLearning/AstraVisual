namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what an arrow is for and what its fields mean.
/// </summary>
public sealed class ArrowSpecDescriptor : SpecDescriptor<ArrowSpec>
{
    /// <summary>Describes the arrow and gives an example.</summary>
    public ArrowSpecDescriptor()
    {
        Describe("A line with an arrowhead from one thing to another. It has no \"at\" or \"size\"; its ends say where it goes.");
        Field(arrow => arrow.From, "Where the arrow starts: a component id, such as \"app\", or a place.");
        Field(arrow => arrow.To, "Where the arrow points: a component id, such as \"cache\", or a place.");
        Field(arrow => arrow.Label, "A word or two sitting on the middle of the arrow, such as asks.");
        Field(arrow => arrow.Via, "A place the arrow bends through; without one, the arrow is straight.");
        Example(new ArrowSpec { Id = "asks", From = new Anchor.OnComponent("app"), To = new Anchor.OnComponent("cache"), Label = "asks" });
    }
}
