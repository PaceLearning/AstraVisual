namespace AstraVisual.Sample;

/// <summary>
/// Makes the arrow a line from its start to where it points, with a head where it points.
/// </summary>
public sealed class ArrowSpecLine : SpecLine<ArrowSpec>
{
    /// <summary>Marks the arrow's two ends.</summary>
    public ArrowSpecLine()
    {
        Between(arrow => arrow.From, arrow => arrow.To);
        Heads(LineHeads.End);
    }
}
