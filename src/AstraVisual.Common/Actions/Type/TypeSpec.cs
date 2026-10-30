namespace AstraVisual.Common;

/// <summary>
/// Types components' words out one by one when the state starts, as if someone were writing them.
/// </summary>
public sealed record TypeSpec : StepActionSpec
{
    /// <summary>The ids of the components to type out, such as lookup.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
