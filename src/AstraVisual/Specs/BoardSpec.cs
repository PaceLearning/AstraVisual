namespace AstraVisual;

/// <summary>
/// A whole board: the components drawn on it, the states it can be in and the handlers it listens with in every state.
/// </summary>
public sealed record BoardSpec
{
    /// <summary>The board's title.</summary>
    public string? Title { get; init; }
    /// <summary>How big the board is, in board units; without one, an open board that grows as things are drawn on it.</summary>
    public Size? Canvas { get; init; }
    /// <summary>
    /// Whether a reader may draw on the board, with the tools the app gives them; without it, the board can only be
    /// looked at. What the tools are, and what becomes of the drawing, is the app's.
    /// </summary>
    public bool? Drawable { get; init; }
    /// <summary>Everything drawn on the board.</summary>
    public required IReadOnlyList<ComponentSpec> Components { get; init; }
    /// <summary>
    /// The states of the board, which Next plays in order unless a handler goes elsewhere; without any, the board is a
    /// drawing with nothing to present.
    /// </summary>
    public IReadOnlyList<StateSpec>? States { get; init; }
    /// <summary>The handlers heard in every state, after those of the current state and its parents.</summary>
    public IReadOnlyList<HandlerSpec>? On { get; init; }
}
