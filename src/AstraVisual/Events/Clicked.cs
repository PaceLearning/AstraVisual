namespace AstraVisual;

/// <summary>
/// Raised when the reader clicks a component, or a part of one, while a handler in the current state, a parent of it or
/// the board could hear it, with the component's id, or its id, a # and the part, as its source. Anywhere else a click
/// selects, as it always does.
/// </summary>
public sealed record Clicked : BoardEvent;
