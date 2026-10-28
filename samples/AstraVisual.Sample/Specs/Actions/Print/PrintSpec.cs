namespace AstraVisual.Sample;

/// <summary>
/// Shows what a program has printed so far in a window while the state plays, typing out the lines the state before
/// didn't show.
/// </summary>
public sealed record PrintSpec : StepActionSpec
{
    /// <summary>The id of the window, usually a terminal, such as out.</summary>
    public required string Component { get; init; }

    /// <summary>Every line printed so far, in order. At most 12, each at most 80 characters.</summary>
    public required IReadOnlyList<string> Lines { get; init; }
}
