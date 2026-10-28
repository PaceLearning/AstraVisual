namespace AstraVisual;

/// <summary>
/// Something that happened on a board, such as the reader answering a question or an action finishing. An event is
/// plain data. The library raises a few of its own, and an app adds its own by deriving from this record and
/// registering it with <c>AddEvent</c>. Whoever raises an event never knows who listens; every handler that fits it runs.
/// </summary>
public abstract record BoardEvent
{
    /// <summary>
    /// The id of the action, component or state that raised the event, which a handler's <c>from</c> is compared with.
    /// The board fills it in when the event is raised, so a view never sets it.
    /// </summary>
    public string? Source { get; init; }
}
