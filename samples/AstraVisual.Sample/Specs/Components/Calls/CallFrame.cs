using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// One frame of a call stack: the function running, its locals, the line it is on, which call it is and, once it is
/// about to return, what it returns.
/// </summary>
public sealed record CallFrame
{
    /// <summary>The function's name, such as factorial. At most 24 characters.</summary>
    public required string Name { get; init; }

    /// <summary>Its locals, in order, when it has any. At most 4, each value at most 16 characters.</summary>
    public IReadOnlyList<NamedValue>? Vars { get; init; }

    /// <summary>What it is about to return, shown on a tag, once it is. At most 16 characters.</summary>
    public string? Returns { get; init; }

    /// <summary>
    /// The line the frame is on, 1 to 999: for a waiting frame, the line where it called the frame above it and will
    /// carry on. Shown as a small muted tag beside the name.
    /// </summary>
    public int? Line { get; init; }

    /// <summary>
    /// Which call this frame is, 1 to 12 characters and unique within a stack, so a view can tell a new call of the same
    /// function at the same height from the one that just returned.
    /// </summary>
    public string? Key { get; init; }
}
