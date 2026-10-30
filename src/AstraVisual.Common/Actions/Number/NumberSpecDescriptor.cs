namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a number is for and what its fields mean.
/// </summary>
public sealed class NumberSpecDescriptor : SpecDescriptor<NumberSpec>
{
    /// <summary>Describes the number and gives an example.</summary>
    public NumberSpecDescriptor()
    {
        Describe("A number in a circle to the left of a component while its state plays, to say which comes first, second and third. Put several in one state to number a whole path.");
        Field(number => number.At, "The component the number is on, such as \"cache\", or a place.");
        Field(number => number.Value, "The number in the circle, from 1 to 99.");
        Example(new NumberSpec { At = new Anchor.OnComponent("cache"), Value = 2 });
    }
}
