namespace AstraVisual.Common;

/// <summary>
/// A box on the canvas standing for one thing, such as a client, a server or a database. Written here, in the sample,
/// to follow how far the library lets a client define its own blocks: today it can derive the record, and that is all.
/// </summary>
public sealed record CardSpec : ComponentSpec
{
    /// <summary>The size a card takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(200, 110);

    /// <summary>The name on the card, such as Server. At most 30 characters.</summary>
    public required string Label { get; init; }

    /// <summary>A short line under the name, such as Node.js on port 3000. At most 60 characters.</summary>
    public string? Detail { get; init; }
}
