namespace AstraVisual.Common;

/// <summary>
/// Draws attention to one or more components during a state, such as the client and the server a request travels between.
/// </summary>
public sealed record HighlightSpec : StepActionSpec
{
    /// <summary>The ids of the components to highlight, such as client.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
