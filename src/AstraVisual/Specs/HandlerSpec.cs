namespace AstraVisual;

/// <summary>
/// What a state, or the board itself, does when an event comes: actions to start, a state to go to, or both. Every
/// handler whose event, source and match fit runs its actions; of those with somewhere to go, the nearest one moves the
/// board.
/// </summary>
public sealed record HandlerSpec
{
    /// <summary>The name of the event, built in, such as <c>"clicked"</c>, or registered by the app.</summary>
    public required string Event { get; init; }
    /// <summary>
    /// The id of the action, component, part or state the event must come from; without one, the event from anywhere.
    /// </summary>
    public string? From { get; init; }
    /// <summary>
    /// The event's match, read into the record the app registered for it, which implements
    /// <see cref="IEventMatch{TEvent}"/>; without one, every event of that name fits.
    /// </summary>
    public object? Match { get; init; }
    /// <summary>The actions started when the handler runs. Their own <c>after</c> counts from that moment.</summary>
    public IReadOnlyList<StepActionSpec>? Do { get; init; }
    /// <summary>Where the board goes after the handler runs: a state id, <c>"next"</c>, <c>"back"</c> or <c>"end"</c>.</summary>
    public string? Go { get; init; }
    /// <summary>
    /// How long after the event the board goes, in milliseconds, so a reaction can play before the board moves.
    /// </summary>
    public int? After { get; init; }
}
