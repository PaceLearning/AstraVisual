namespace AstraVisual;

/// <summary>
/// One step of a board, played one after another like the slides of a presentation.
/// </summary>
public sealed record StepSpec
{
    /// <summary>The step's title, shown in the presentation outline.</summary>
    public string? Title { get; init; }
    /// <summary>Notes for whoever presents the step, never shown on the board.</summary>
    public string? Notes { get; init; }
    /// <summary>The ids of the components the step is about, which the camera fits; without one, the whole board.</summary>
    public IReadOnlyList<string>? Camera { get; init; }
    /// <summary>What happens during the step, in order; without any, the step only moves the camera.</summary>
    public IReadOnlyList<StepActionSpec>? Actions { get; init; }
}
