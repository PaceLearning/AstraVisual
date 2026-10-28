namespace AstraVisual;

/// <summary>
/// Anything drawn on a board, such as a card or a sticky note. Each type of component is a record deriving from this
/// one, named in JSON by <c>"type"</c>.
/// </summary>
public abstract record ComponentSpec
{
    /// <summary>The component's id, unique on its board, which states and step actions use to point at it.</summary>
    public required string Id { get; init; }
    /// <summary>Where the component's top left corner sits on the board.</summary>
    public Point? At { get; init; }
    /// <summary>How big the component is; without one, the default size of its type.</summary>
    public Size? Size { get; init; }
    /// <summary>
    /// The colour the board draws the component's outline, line or stroke in, written in JSON as a name such as
    /// <c>"red"</c>; without one, the board's ink.
    /// </summary>
    public Palette? Colour { get; init; }
}
