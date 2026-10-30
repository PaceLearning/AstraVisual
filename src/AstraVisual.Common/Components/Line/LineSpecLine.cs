namespace AstraVisual.Common;

/// <summary>
/// Makes the line a line from its start to its end with no heads, whose ends a person can drag and which can bend.
/// </summary>
public sealed class LineSpecLine : SpecLine<LineSpec>
{
    /// <summary>Marks the line's two ends.</summary>
    public LineSpecLine()
    {
        Between(line => line.From, line => line.To, (line, from, to, via) => line with { From = from, To = to, Via = via });
        Bend(line => line.Via);
        Heads(LineHeads.None);
    }
}
