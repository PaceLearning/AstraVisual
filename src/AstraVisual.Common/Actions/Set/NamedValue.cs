namespace AstraVisual.Common;

/// <summary>
/// One value with the name of what holds it: a variable's name, or the index shown under a cell or a node.
/// </summary>
public sealed record NamedValue
{
    /// <summary>The name: a variable such as lo, an index under a cell such as 4, or a tree position such as 2.</summary>
    public required string Name { get; init; }

    /// <summary>The value, as text; "" means empty or not yet assigned.</summary>
    public required string Value { get; init; }
}
