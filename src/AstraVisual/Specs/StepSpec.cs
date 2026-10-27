namespace AstraVisual;

/// <summary>
/// One step of a board, played one after another like the slides of a presentation.
/// </summary>
public sealed record StepSpec
{
    /// <summary>The step's title, shown in the presentation outline.</summary>
    public string? Title { get; init; }
    /// <summary>Notes for whoever presents the step, never shown on the board.</summary>
    public string? Notes { get; init; }
    /// <summary>
    /// The ids of the components the step is about, which the camera fits, each either a whole component, such as
    /// <c>"cell"</c>, or a part of one, such as <c>"cell#nucleus"</c>, which the camera fits once the board measures where
    /// the component's view draws it; without any, and without <see cref="CameraAreas"/>, the whole board.
    /// </summary>
    public IReadOnlyList<string>? Camera { get; init; }
    /// <summary>
    /// The rectangles of the board the camera fits as well as <see cref="Camera"/>'s components, written in JSON in the
    /// same camera list as objects such as <c>{ "x": 100, "y": 80, "width": 300, "height": 200 }</c>, in board units.
    /// Components that overlap one stay in focus.
    /// </summary>
    public IReadOnlyList<Box>? CameraAreas { get; init; }
    /// <summary>What happens during the step, in order; without any, the step only moves the camera.</summary>
    public IReadOnlyList<StepActionSpec>? Actions { get; init; }
    /// <summary>
    /// How long the step plays before the board moves on to the next one by itself, in milliseconds from 500 to 600000;
    /// without one, the board waits for the person. The board doesn't move on once the person pauses it or touches it.
    /// </summary>
    public int? Hold { get; init; }
}
