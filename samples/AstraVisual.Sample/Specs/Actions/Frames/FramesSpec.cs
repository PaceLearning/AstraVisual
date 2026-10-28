namespace AstraVisual.Sample;

/// <summary>
/// Sets the whole call stack a calls component shows while the state plays, bottom frame first, so the view can show
/// what was pushed and popped since the state before.
/// </summary>
public sealed record FramesSpec : StepActionSpec
{
    /// <summary>The id of the calls component, such as stack.</summary>
    public required string Component { get; init; }

    /// <summary>The frames as they are during the state, the first call first. At most 8.</summary>
    public required IReadOnlyList<CallFrame> Frames { get; init; }
}
