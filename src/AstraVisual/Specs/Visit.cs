namespace AstraVisual;

/// <summary>
/// One state on the path a board has taken: the state entered and the events raised while it was current, in order.
/// The board's picture at any moment is worked out from its path alone, so Back, a jump and a reload all show what
/// playing there would.
/// </summary>
/// <param name="State">The name of the state, its id or, without one, its path such as <c>states[2]</c>.</param>
/// <param name="Events">The events raised while the state was current, the earliest first.</param>
public sealed record Visit(string State, IReadOnlyList<RaisedEvent> Events);

/// <summary>
/// One event raised while a state was current, with when it was raised and the handlers that fired for it, so the
/// actions they started can be worked out again from the path.
/// </summary>
/// <param name="Event">The event, with its source filled in.</param>
/// <param name="At">How long after the state was entered the event was raised, in milliseconds.</param>
/// <param name="Fired">
/// The handlers that fit the event, the nearest first: the current state's, then each parent's from the innermost out,
/// then the board's. The first of them with a <c>go</c> is the one that moved the board.
/// </param>
public sealed record RaisedEvent(BoardEvent Event, int At, IReadOnlyList<HeardHandler> Fired);

/// <summary>
/// A handler heard while a state is current, with where it is written on the board.
/// </summary>
/// <param name="Handler">The handler.</param>
/// <param name="Path">Where the handler is in the board's JSON, such as <c>states[2].on[0]</c> or <c>on[1]</c>.</param>
public sealed record HeardHandler(HandlerSpec Handler, string Path);
