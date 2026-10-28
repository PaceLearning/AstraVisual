namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a circle is for and what its fields mean.
/// </summary>
public sealed class CircleSpecDescriptor : SpecDescriptor<CircleSpec>
{
    /// <summary>Describes the circle and gives an example.</summary>
    public CircleSpecDescriptor()
    {
        Describe("A round box standing for one thing, such as a state, an actor or a node in a graph. Default size 150 by 150; an oval if the size isn't square. Lines meet its round edge.");
        Field(circle => circle.Label, "The name in the circle, such as Idle. At most 30 characters.");
        Field(circle => circle.Detail, "A short second line under the name, such as waits for input. At most 60 characters.");
        Example(new CircleSpec { Id = "idle", At = new Point(100, 200), Label = "Idle", Detail = "waits for input", Colour = Palette.Teal });
    }
}
