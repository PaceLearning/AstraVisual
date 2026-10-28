namespace AstraVisual;

/// <summary>
/// Describes one of the events the library raises itself, which have no match, with the text it is built with.
/// </summary>
/// <typeparam name="TEvent">The built in event being described.</typeparam>
internal sealed class BuiltInEventDescriptor<TEvent> : EventDescriptor<TEvent> where TEvent : BoardEvent
{
    /// <summary>Describes the event with <paramref name="purpose"/>.</summary>
    public BuiltInEventDescriptor(string purpose)
    {
        Describe(purpose);
    }
}
