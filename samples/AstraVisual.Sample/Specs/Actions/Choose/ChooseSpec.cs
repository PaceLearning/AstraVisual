namespace AstraVisual.Sample;

/// <summary>
/// A small question beside a component: a line of text and two to four buttons. Pressing one raises answered.
/// </summary>
public sealed record ChooseSpec : StepActionSpec
{
    /// <summary>The most a question grows to, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 160);

    /// <summary>Where the question shows: beside a component, such as "cache".</summary>
    public required Anchor At { get; init; }

    /// <summary>The question. At most 120 characters.</summary>
    public required string Text { get; init; }

    /// <summary>The buttons, in order. Two to four, each at most 30 characters.</summary>
    public required IReadOnlyList<string> Options { get; init; }
}
