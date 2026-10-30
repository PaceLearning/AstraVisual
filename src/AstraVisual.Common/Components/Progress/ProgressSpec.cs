namespace AstraVisual.Common;

/// <summary>
/// A bar filled part of the way, from 0 to 100, with a label above it, for how full, how far or how likely.
/// </summary>
public sealed record ProgressSpec : ComponentSpec
{
    /// <summary>The size a progress bar takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 56);

    /// <summary>How full the bar is, from 0 to 100.</summary>
    public required double Value { get; init; }

    /// <summary>What the bar measures, above it, such as cache hits. At most 40 characters.</summary>
    public string? Label { get; init; }
}
