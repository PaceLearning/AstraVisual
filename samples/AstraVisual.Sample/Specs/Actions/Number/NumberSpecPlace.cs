namespace AstraVisual.Sample;

/// <summary>
/// Puts the number to the left of the component, by its top.
/// </summary>
public sealed class NumberSpecPlace : SpecPlace<NumberSpec>
{
    /// <summary>Marks where the number is anchored and on which side.</summary>
    public NumberSpecPlace()
    {
        Near(number => number.At, Side.Left);
    }
}
