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
}
