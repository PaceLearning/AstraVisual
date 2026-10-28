namespace AstraVisual.Sample;

/// <summary>
/// Big words that show above a component, or at a place, while its state plays, for the state's one point.
/// </summary>
public sealed record BannerSpec : StepActionSpec
{
    /// <summary>The most a banner grows to, in board units; it takes the size its text needs up to this.</summary>
    public static readonly Size DefaultSize = new(480, 90);

    /// <summary>Where the banner shows: above a component, such as "cache", or at a place.</summary>
    public required Anchor At { get; init; }

    /// <summary>What the banner says, in a few big words. At most 60 characters.</summary>
    public required string Text { get; init; }
}
