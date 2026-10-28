using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// Nodes joined by next pointers, each a box with a value and a pointer cell, the last pointing at nothing: a linked
/// list, a git history, a queue of callbacks.
/// </summary>
public sealed record ChainSpec : ComponentSpec
{
    /// <summary>The size a chain takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(480, 110);

    /// <summary>The node values in order from the head. At most 8, each at most 12 characters.</summary>
    public required IReadOnlyList<string> Items { get; init; }

    /// <summary>A name above the nodes, such as head. At most 40 characters.</summary>
    public string? Label { get; init; }

    /// <summary>What comes after the last node; without one, a null tag.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ChainEnd End { get; init; }
}
