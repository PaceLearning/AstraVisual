namespace AstraVisual.Sample;

/// <summary>
/// One event on a trend, drawn as a dashed upright mark at a point with its text at the top.
/// </summary>
public sealed record TrendEvent
{
    /// <summary>The point the event happened at, counting from 1 at the left.</summary>
    public required int At { get; init; }

    /// <summary>What happened, such as clean air. At most 24 characters.</summary>
    public required string Text { get; init; }
}
