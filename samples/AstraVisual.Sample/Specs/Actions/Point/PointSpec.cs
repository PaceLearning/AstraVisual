namespace AstraVisual.Sample;

/// <summary>
/// A hand pointing at a component from its left while its state plays, with a word or two beside it, for "look here".
/// </summary>
public sealed record PointSpec : StepActionSpec
{
    /// <summary>The most a pointer grows to, in board units; it takes the size its text needs up to this.</summary>
    public static readonly Size DefaultSize = new(220, 48);

    /// <summary>The component the hand points at, such as "cache", or a place it points from.</summary>
    public required Anchor At { get; init; }

    /// <summary>A word or two beside the hand, such as start here. At most 40 characters.</summary>
    public string? Text { get; init; }
}
