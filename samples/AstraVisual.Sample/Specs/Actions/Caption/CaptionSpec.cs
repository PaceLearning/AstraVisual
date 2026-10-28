namespace AstraVisual.Sample;

/// <summary>
/// A line of words that shows under a component, or at a place, while its state plays, like a subtitle.
/// </summary>
public sealed record CaptionSpec : StepActionSpec
{
    /// <summary>The most a caption grows to, in board units; it takes the size its text needs up to this.</summary>
    public static readonly Size DefaultSize = new(280, 80);

    /// <summary>Where the caption shows: under a component, such as "cache", or at a place.</summary>
    public required Anchor At { get; init; }

    /// <summary>What the caption says. At most 160 characters.</summary>
    public required string Text { get; init; }
}
