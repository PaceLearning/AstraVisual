namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a stack is for and what its fields mean.
/// </summary>
public sealed class StackSpecDescriptor : SpecDescriptor<StackSpec>
{
    /// <summary>Describes the stack and gives an example.</summary>
    public StackSpecDescriptor()
    {
        Describe("Layers piled one on another, the top one first, drawn in its colour, for things that sit on each other: the layers of a network, of an app. Default size 220 by 200; about 34 units per layer. A state can pick layers out of it by number, counting from 1 at the top.");
        Field(stack => stack.Layers, "The layers from the top down, each a short name. At most 10, each at most 30 characters.");
        Field(stack => stack.Label, "A name under the pile, such as OSI model. At most 40 characters.");
        Example(new StackSpec { Id = "layers", At = new Point(1000, 760), Layers = ["Browser", "App server", "Cache", "Database"], Label = "the stack", Colour = Palette.Teal });
    }
}
