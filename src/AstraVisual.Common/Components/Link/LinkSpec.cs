namespace AstraVisual.Common;

/// <summary>
/// A line with an arrowhead at both ends, for two things that talk to each other both ways, with a short label on it.
/// </summary>
public sealed record LinkSpec : ComponentSpec
{
    /// <summary>The size of the box the label sits in, centred on the middle of the link, in board units.</summary>
    public static readonly Size LabelSize = new(120, 28);

    /// <summary>One end: a component id, such as "app", or a place.</summary>
    public required Anchor From { get; init; }

    /// <summary>The other end: a component id, such as "cache", or a place.</summary>
    public required Anchor To { get; init; }

    /// <summary>A word or two on the link, such as syncs.</summary>
    public string? Label { get; init; }

    /// <summary>The point the link bends through, or none for a straight link.</summary>
    public Point? Via { get; init; }
}
