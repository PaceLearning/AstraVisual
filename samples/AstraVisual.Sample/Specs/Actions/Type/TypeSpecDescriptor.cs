namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a type is for and what its fields mean.
/// </summary>
public sealed class TypeSpecDescriptor : SpecDescriptor<TypeSpec>
{
    /// <summary>Describes the type and gives an example.</summary>
    public TypeSpecDescriptor()
    {
        Describe("Types components' words out one by one over a second and a half when the state starts, as if someone were writing them. Only a text, a code box, a quote, a callout or a window.");
        Field(type => type.Components, "The ids of the components to type out, at least one.");
        Example(new TypeSpec { Components = ["lookup"] });
    }
}
