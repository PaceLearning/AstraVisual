namespace AstraVisual.Sample;

/// <summary>
/// Puts the question to the right of the component it is about.
/// </summary>
public sealed class ChooseSpecPlace : SpecPlace<ChooseSpec>
{
    /// <summary>Marks where the question is anchored and on which side.</summary>
    public ChooseSpecPlace()
    {
        Near(choose => choose.At, Side.Right);
    }
}
