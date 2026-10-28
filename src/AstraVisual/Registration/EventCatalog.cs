namespace AstraVisual;

/// <summary>
/// Every event the library and the app have registered, looked up by its name in JSON or by its type.
/// </summary>
public sealed class EventCatalog
{
    private readonly Dictionary<string, EventRegistration> _events = new(StringComparer.Ordinal);

    /// <summary>
    /// Builds the catalog, refusing two events with the same name and one event registered under two names, since a raised
    /// event is found by its type.
    /// </summary>
    public EventCatalog(IEnumerable<EventRegistration> events)
    {
        foreach (var registration in events)
        {
            if (_events.ContainsKey(registration.Name))
                throw new InvalidOperationException($"Two events are registered as '{registration.Name}'. Each event needs its own name.");

            if (_events.Values.FirstOrDefault(earlier => earlier.Event == registration.Event) is { } twice)
                throw new InvalidOperationException($"{registration.Event.Name} is registered as both '{twice.Name}' and '{registration.Name}'. Each event needs one name.");

            _events[registration.Name] = registration;
        }
    }

    /// <summary>Every registered event, the built in ones among them.</summary>
    public IReadOnlyCollection<EventRegistration> All => _events.Values;

    /// <summary>The event registered as <paramref name="name"/>, or null when there is none.</summary>
    public EventRegistration? Find(string name)
    {
        return _events.GetValueOrDefault(name);
    }

    /// <summary>The registration of the event record <paramref name="type"/>, or null when it was never registered.</summary>
    public EventRegistration? Find(Type type)
    {
        return _events.Values.FirstOrDefault(registration => registration.Event == type);
    }

    /// <summary>
    /// Every handler that fires for <paramref name="raised"/> while the state named <paramref name="state"/> is current
    /// on <paramref name="board"/>, the nearest first: the state's own, then each parent's from the innermost out, then
    /// the board's. A handler fires when its event is the one raised, its <c>from</c> is missing, is the event's source
    /// or names the component whose part the event came from, and its match, if any, fits. The first of them with a
    /// <c>go</c> is the one that moves the board. Empty for an event that was never registered.
    /// </summary>
    public IReadOnlyList<HeardHandler> Hear(BoardSpec board, string state, BoardEvent raised)
    {
        var registration = Find(raised.GetType());

        if (registration is null)
            return [];

        Func<string?, bool> from = named => named is null || named == raised.Source || (raised.Source is { } source && source.StartsWith($"{named}#", StringComparison.Ordinal));

        return [.. StatePath.Heard(board, state).Where(heard => heard.Handler.Event == registration.Name && from(heard.Handler.From) && registration.Fits(raised, heard.Handler.Match))];
    }
}
