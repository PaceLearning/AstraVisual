namespace AstraVisual.Common;

/// <summary>
/// Hides components' words while the state plays, for something that isn't there yet or is already gone.
/// </summary>
public sealed record HideSpec : StepActionSpec
{
    /// <summary>The ids of the components to hide, such as newnode.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
