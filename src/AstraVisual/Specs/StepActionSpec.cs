using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Something that happens during a step, such as a highlight or a popup. Each type of action is a record deriving from
/// this one, named in JSON by <c>"do"</c>. Every action can also say whether its effects stay on in later steps, how
/// long into its step it starts, and which side of its anchor its view goes on.
/// </summary>
public abstract record StepActionSpec
{
    /// <summary>
    /// Whether the effects this action applies stay on in the steps after its own, until a later action applies the same
    /// effect to the same component. Only an action without a view can be kept; a view shows during its own step alone.
    /// </summary>
    [JsonPropertyName("keep")]
    public bool? Keep { get; init; }

    /// <summary>
    /// How long the step plays before this action starts, in milliseconds from 0 to 10000; without one, the action starts
    /// with its step. Its effects and its view only appear once the step has played this long.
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
