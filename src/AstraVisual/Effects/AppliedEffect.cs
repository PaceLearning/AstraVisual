namespace AstraVisual;

/// <summary>
/// An effect a step action applies to one component, at the path of that component's id, such as
/// <c>components[1]</c> inside a highlight or <c>states[0].actions[0].components[1]</c> on the board.
/// </summary>
/// <param name="Path">Where the component's id is, written the way the JSON is nested.</param>
/// <param name="Id">The id of the component the effect lands on.</param>
/// <param name="Effect">The effect.</param>
public sealed record AppliedEffect(string Path, string Id, Effect Effect)
{
    /// <summary>
    /// Whether the effect was kept from an earlier state by an action with <c>"keep"</c>, rather than applied in the state
    /// that is playing. A view doesn't start a kept effect again when the state changes and the effect stays the same.
    /// </summary>
    public bool Kept { get; init; }
}
