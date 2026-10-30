namespace AstraVisual.Common;

/// <summary>
/// Pins a badge on components' top right corner while the state plays: a tick, a cross, a question mark, a star or a
/// warning sign.
/// </summary>
public sealed record MarkSpec : StepActionSpec
{
    /// <summary>The ids of the components to badge, such as cache.</summary>
    public required IReadOnlyList<string> Components { get; init; }

    /// <summary>Which badge.</summary>
    public required MarkKind Kind { get; init; }
}
