namespace AstraVisual.Sample;

/// <summary>
/// A cylinder, the usual drawing of a database or any store of data, with a name on it.
/// </summary>
public sealed record DatabaseSpec : ComponentSpec
{
    /// <summary>The size a database takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(160, 150);

    /// <summary>The name on the cylinder, such as Orders. At most 30 characters.</summary>
    public required string Label { get; init; }

    /// <summary>A short line under the name, such as Postgres. At most 60 characters.</summary>
    public string? Detail { get; init; }
}
