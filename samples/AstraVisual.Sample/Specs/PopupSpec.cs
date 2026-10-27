namespace AstraVisual.Sample;

/// <summary>
/// A short note that shows beside a component, or at a place, while its step plays.
/// </summary>
public sealed record PopupSpec : StepActionSpec
{
    /// <summary>The size of the note, in board units.</summary>
    public static readonly Size DefaultSize = new(220, 80);

    /// <summary>Where the popup shows: beside a component, such as "cache", or at a place.</summary>
    public required Anchor At { get; init; }

    /// <summary>What the popup says. At most 120 characters.</summary>
    public required string Text { get; init; }
}
