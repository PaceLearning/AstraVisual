namespace AstraVisual.Common;

/// <summary>
/// A round box standing for one thing, such as a state, an actor or a node in a graph, with a name in the middle.
/// </summary>
public sealed record CircleSpec : ComponentSpec
{
    /// <summary>The size a circle takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(150, 150);

    /// <summary>The name in the circle, such as Idle. At most 30 characters.</summary>
    public required string Label { get; init; }

    /// <summary>A short line under the name, such as waits for input. At most 60 characters.</summary>
    public string? Detail { get; init; }
}
