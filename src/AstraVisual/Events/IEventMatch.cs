namespace AstraVisual;

/// <summary>
/// What a handler listens for, written by the board under <c>match</c>, such as <c>{ "is": "Ask again later" }</c>. An app
/// implements it once per event as a record whose properties are the fields a board may write, and says in
/// <see cref="Fits"/> whether a raised event fits them. The library reads a handler's match into that record and asks it,
/// and never looks at the fields itself.
/// </summary>
/// <typeparam name="TEvent">The event this match filters.</typeparam>
public interface IEventMatch<in TEvent> where TEvent : BoardEvent
{
    /// <summary>Whether a raised event fits this match.</summary>
    bool Fits(TEvent raised);
}
