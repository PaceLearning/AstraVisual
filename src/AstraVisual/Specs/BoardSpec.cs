namespace AstraVisual;

/// <summary>
/// A whole board: the components drawn on it and the steps that play them like the slides of a presentation.
/// </summary>
public sealed record BoardSpec
{
    /// <summary>The board's title.</summary>
    public string? Title { get; init; }
    /// <summary>How big the board is, in board units; without one, an open board that grows as things are drawn on it.</summary>
    public Size? Canvas { get; init; }
    /// <summary>Everything drawn on the board.</summary>
    public required IReadOnlyList<ComponentSpec> Components { get; init; }
    /// <summary>The steps of the board, played in order; without any, the board is a drawing with nothing to present.</summary>
    public IReadOnlyList<StepSpec>? Steps { get; init; }
}
