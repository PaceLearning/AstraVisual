namespace AstraVisual.Sample;

/// <summary>
/// A call stack: frames that appear when a function is called, hold its locals while it runs and leave when it
/// returns, for functions, recursion and the debugger picture. A state sets the whole stack with a frames action.
/// </summary>
public sealed record CallsSpec : ComponentSpec
{
    /// <summary>The size a call stack takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 240);

    /// <summary>The frames shown when no state sets them, the first call first; without any, an empty stack. At most 8.</summary>
    public IReadOnlyList<CallFrame>? Frames { get; init; }

    /// <summary>A name above the pile, such as call stack. At most 40 characters.</summary>
    public string? Label { get; init; }
}
