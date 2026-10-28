namespace AstraVisual.Sample;

/// <summary>
/// Makes the link a line between its two ends with a head at each, whose ends a person can drag and which can bend.
/// </summary>
public sealed class LinkSpecLine : SpecLine<LinkSpec>
{
    /// <summary>Marks the link's two ends.</summary>
    public LinkSpecLine()
    {
        Between(link => link.From, link => link.To, (link, from, to, via) => link with { From = from, To = to, Via = via });
        Bend(link => link.Via);
        Heads(LineHeads.Both);
    }
}
