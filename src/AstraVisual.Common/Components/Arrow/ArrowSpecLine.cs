namespace AstraVisual.Common;

/// <summary>
/// Makes the arrow a line from its start to where it points, with a head where it points, whose ends a person can drag and which can bend.
/// </summary>
public sealed class ArrowSpecLine : SpecLine<ArrowSpec>
{
    /// <summary>Marks the arrow's two ends.</summary>
    public ArrowSpecLine()
    {
        Between(arrow => arrow.From, arrow => arrow.To, (arrow, from, to, via) => arrow with { From = from, To = to, Via = via });
        Bend(arrow => arrow.Via);
        Heads(LineHeads.End);
    }
}
