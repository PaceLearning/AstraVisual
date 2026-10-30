namespace AstraVisual.Common;

/// <summary>
/// A small table with a header row and a few rows of cells under it.
/// </summary>
public sealed record TableSpec : ComponentSpec
{
    /// <summary>The size a table takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(360, 180);

    /// <summary>The header row, one name per column. At most 6, each at most 30 characters.</summary>
    public required IReadOnlyList<string> Columns { get; init; }

    /// <summary>The rows, each a list with one cell per column. At most 10, each cell at most 40 characters.</summary>
    public required IReadOnlyList<IReadOnlyList<string>> Rows { get; init; }
}
