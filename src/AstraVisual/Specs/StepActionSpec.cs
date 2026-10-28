using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Something that happens in a state, such as a highlight or a popup, started when the state is entered or when a handler
/// runs. Each type of action is a record deriving from this one, named in JSON by <c>"do"</c>. Every action can also have
/// an id, say whether its effects stay on in later states, how long after it is started it begins, and which side of its
/// anchor its view goes on.
/// </summary>
public abstract record StepActionSpec
{
    /// <summary>
    /// The action's id, unique on the board, which a handler's <c>from</c> names to hear the events the action raises,
    /// such as its <c>done</c>; without one, nothing can listen to it.
    /// </summary>
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Whether the effects this action applies stay on in the states after its own, until a later action applies the
    /// same effect to the same component. Only an action without a view can be kept; a view shows during its own state
    /// alone.
    /// </summary>
    [JsonPropertyName("keep")]
    public bool? Keep { get; init; }

    /// <summary>
    /// How long after it is started this action begins, in milliseconds from 0 to 10000, counted from entering its state
    /// or from the handler that started it; without one, it begins at once. Its effects and its view only appear then.
    /// </summary>
    [JsonPropertyName("after")]
    public int? After { get; init; }

    /// <summary>
    /// Which side of the component it is anchored on this action's view goes on, overriding the side its type was
    /// registered with; <see cref="Side.Auto"/> picks the side with the most free room. Without one, the registered side.
    /// Only an action whose view is anchored on a component can have one.
    /// </summary>
    [JsonPropertyName("side")]
    public Side? ViewSide { get; init; }
}
