namespace AstraVisual.Sample;

/// <summary>
/// One variable of a running program: its name, its value and, when worth showing, its type.
/// </summary>
public sealed record Variable
{
    /// <summary>The variable's name, such as lo. At most 16 characters.</summary>
    public required string Name { get; init; }

    /// <summary>Its value, as text; "" means not yet assigned. At most 24 characters.</summary>
    public required string Value { get; init; }

    /// <summary>Its type, such as int, when worth showing. At most 12 characters.</summary>
    public string? Type { get; init; }
}
