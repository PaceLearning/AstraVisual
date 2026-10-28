namespace AstraVisual.Sample;

/// <summary>
/// An arrow from one component or place to another, such as from the app to its cache, with a short label on it.
/// </summary>
public sealed record ArrowSpec : ComponentSpec
{
    /// <summary>The size of the box the label sits in, centred on the middle of the arrow, in board units.</summary>
    public static readonly Size LabelSize = new(120, 28);

    /// <summary>Where the arrow starts: a component id, such as "app", or a place.</summary>
    public required Anchor From { get; init; }

    /// <summary>Where the arrow points: a component id, such as "cache", or a place.</summary>
    public required Anchor To { get; init; }

    /// <summary>A word or two on the arrow, such as asks.</summary>
    public string? Label { get; init; }

    /// <summary>The point the arrow bends through, or none for a straight arrow.</summary>
    public Point? Via { get; init; }
}
