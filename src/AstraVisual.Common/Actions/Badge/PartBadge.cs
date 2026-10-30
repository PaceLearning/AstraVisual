namespace AstraVisual.Common;

/// <summary>
/// A few characters written on one part of a component, such as the value a call returned on its node.
/// </summary>
public sealed record PartBadge
{
    /// <summary>The part it is on, counting from 1 as a pick does.</summary>
    public required int Part { get; init; }

    /// <summary>The text, 1 to 6 characters.</summary>
    public required string Text { get; init; }
}
