namespace AstraVisual;

/// <summary>
/// One state of a board: a place the board can be in, with a camera, the actions that start when it is entered, the
/// handlers that say what happens when an event comes, and optionally child states. Exactly one state is current at a
/// time, with its parents. A list of states without handlers plays one after another, like the slides of a presentation.
/// </summary>
public sealed record StateSpec
{
    /// <summary>
    /// How many states deep states may nest on a board, counting a state in the board's own list as 1, so a board stays
    /// readable and the guide can say how deep to go.
    /// </summary>
    public const int MostDepth = 4;

    /// <summary>
    /// The state's id, unique across the whole board including nested states, which handlers name to go there; without
    /// one, the state is named by its path, such as <c>states[2]</c>.
    /// </summary>
    public string? Id { get; init; }
    /// <summary>The state's title, shown in the presentation outline.</summary>
    public string? Title { get; init; }
    /// <summary>Notes for whoever presents the state, never shown on the board.</summary>
    public string? Notes { get; init; }
    /// <summary>
    /// The ids of the components the state is about, which the camera fits, each either a whole component, such as
    /// <c>"cell"</c>, or a part of one, such as <c>"cell#nucleus"</c>, which the camera fits once the board measures where
    /// the component's view draws it; without any, and without <see cref="CameraAreas"/>, the camera of the nearest parent
    /// that has one, or else the whole board.
    /// </summary>
    public IReadOnlyList<string>? Camera { get; init; }
    /// <summary>
    /// The rectangles of the board the camera fits as well as <see cref="Camera"/>'s components, written in JSON in the
    /// same camera list as objects such as <c>{ "x": 100, "y": 80, "width": 300, "height": 200 }</c>, in board units.
    /// Components that overlap one stay in focus.
    /// </summary>
    public IReadOnlyList<Box>? CameraAreas { get; init; }
    /// <summary>
    /// What happens when the state is entered, in order; without any, the state only moves the camera. A parent's actions
    /// last until the parent is left, across all of its children.
    /// </summary>
    public IReadOnlyList<StepActionSpec>? Actions { get; init; }
    /// <summary>
    /// How long the state plays before the board moves on to the next one by itself, in milliseconds from 500 to 600000;
    /// without one, the board waits for the person. The board doesn't move on once the person pauses it or touches it.
    /// </summary>
    public int? Hold { get; init; }
    /// <summary>
    /// What the state does when an event is raised while it, or one of its children, is current; without any, Next goes
    /// on to the following state.
    /// </summary>
    public IReadOnlyList<HandlerSpec>? On { get; init; }
    /// <summary>
    /// The state's children, at most four states deep on a board. Entering the state enters its first child, and the
    /// state is never current on its own; without any, the state is one the board stops at.
    /// </summary>
    public IReadOnlyList<StateSpec>? States { get; init; }
    /// <summary>
    /// Whether Next is held while the state is current, so pressing it raises nothing until a handler goes somewhere;
    /// without it, Next works.
    /// </summary>
    public bool? Wait { get; init; }
}
