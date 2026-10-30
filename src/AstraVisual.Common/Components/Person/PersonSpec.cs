namespace AstraVisual.Common;

/// <summary>
/// A stick figure with a name under it, for a person in the story: a user, a customer, an admin.
/// </summary>
public sealed record PersonSpec : ComponentSpec
{
    /// <summary>The size a person takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(120, 160);

    /// <summary>The person's name, such as Ana. At most 30 characters.</summary>
    public required string Name { get; init; }

    /// <summary>What they are in the story, such as customer. At most 40 characters.</summary>
    public string? Role { get; init; }
}
