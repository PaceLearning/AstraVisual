namespace AstraVisual;

/// <summary>
/// Says when an event is raised and what its source is, so the AI can read when to listen for it. An event with a match
/// is described with <see cref="EventDescriptor{TEvent, TMatch}"/> instead, which also says what each match field means.
/// </summary>
/// <typeparam name="TEvent">The event being described.</typeparam>
public abstract class EventDescriptor<TEvent> where TEvent : BoardEvent
{
    /// <summary>
    /// When the event is raised and what its source is, such as "Raised when the reader writes an answer. Its source is
    /// the question's id.", or null when it isn't described.
    /// </summary>
    public string? Purpose { get; private set; }

    /// <summary>Says when the event is raised and what its source is.</summary>
    protected void Describe(string purpose)
    {
        Purpose = purpose;
    }
}

/// <summary>
/// Says when an event is raised, what its source is, what each field of its match means and what a match looks like,
/// the way a <see cref="SpecDescriptor{TSpec}"/> says it for a piece, so the AI can read how to write a handler's
/// <c>match</c>. Each field's name in JSON, its type and whether it is required come from the match's JSON information;
/// the descriptor only adds what they mean. <see cref="SpecDescriptor{TSpec}.Purpose"/> holds when the event is raised.
/// </summary>
/// <typeparam name="TEvent">The event being described.</typeparam>
/// <typeparam name="TMatch">The record a handler's match is read into.</typeparam>
public abstract class EventDescriptor<TEvent, TMatch> : SpecDescriptor<TMatch> where TEvent : BoardEvent where TMatch : IEventMatch<TEvent>
{
}
