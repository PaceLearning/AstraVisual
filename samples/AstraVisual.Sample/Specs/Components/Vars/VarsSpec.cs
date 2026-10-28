namespace AstraVisual.Sample;

/// <summary>
/// The variables of a running program as a table of name, value and type: the watch window of a debugger, the locals
/// beside a call stack, the seen set and queue of a graph walk. A state rewrites the values with a set.
/// </summary>
public sealed record VarsSpec : ComponentSpec
{
    /// <summary>The size a vars table takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 160);

    /// <summary>The variables, in order. At most 10, with names unique.</summary>
    public required IReadOnlyList<Variable> Items { get; init; }

    /// <summary>A name above the table, such as locals or watch. At most 40 characters.</summary>
    public string? Label { get; init; }
}
