namespace AstraVisual.Common;

/// <summary>
/// A plain line between two components or places, with no arrowhead, for things that are joined without one leading to
/// the other, with a short label on it.
/// </summary>
public sealed record LineSpec : ComponentSpec
{
    /// <summary>The size of the box the label sits in, centred on the middle of the line, in board units.</summary>
    public static readonly Size LabelSize = new(120, 28);

    /// <summary>Where the line starts: a component id, such as "app", or a place.</summary>
    public required Anchor From { get; init; }

    /// <summary>Where the line ends: a component id, such as "cache", or a place.</summary>
    public required Anchor To { get; init; }

    /// <summary>A word or two on the line, such as same host.</summary>
    public string? Label { get; init; }

    /// <summary>The point the line bends through, or none for a straight line.</summary>
    public Point? Via { get; init; }
}
