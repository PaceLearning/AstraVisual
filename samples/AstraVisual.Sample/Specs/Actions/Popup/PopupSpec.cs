namespace AstraVisual.Sample;

/// <summary>
/// A short note that shows beside a component, or at a place, while its state plays.
/// </summary>
public sealed record PopupSpec : StepActionSpec
{
    /// <summary>The most a popup grows to, in board units; it takes the size its text needs up to this.</summary>
    public static readonly Size DefaultSize = new(240, 100);

    /// <summary>Where the popup shows: beside a component, such as "cache", or at a place.</summary>
    public required Anchor At { get; init; }

    /// <summary>What the popup says. At most 120 characters.</summary>
    public required string Text { get; init; }
}
