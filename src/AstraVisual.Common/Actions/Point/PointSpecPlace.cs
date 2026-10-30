namespace AstraVisual.Common;

/// <summary>
/// Puts the pointer to the left of the component it points at, so the hand points right at it.
/// </summary>
public sealed class PointSpecPlace : SpecPlace<PointSpec>
{
    /// <summary>Marks where the pointer is anchored and on which side.</summary>
    public PointSpecPlace()
    {
        Near(point => point.At, Side.Left);
    }
}
