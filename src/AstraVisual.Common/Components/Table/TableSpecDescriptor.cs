namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a table is for and what its fields mean.
/// </summary>
public sealed class TableSpecDescriptor : SpecDescriptor<TableSpec>
{
    /// <summary>Describes the table and gives an example.</summary>
    public TableSpecDescriptor()
    {
        Describe("A small table with a header row and a few rows of cells under it. Default size 360 by 180; about 30 units per row. A state can pick rows out of it by number, counting from 1.");
        Field(table => table.Columns, "The header row, one name per column. At most 6, each at most 30 characters.");
        Field(table => table.Rows, "The rows, each a list with one cell per column, as text. At most 10, each cell at most 40 characters.");
        Example(new TableSpec { Id = "latency", At = new Point(600, 600), Columns = ["Where", "Read takes"], Rows = [["Memory", "0.1 ms"], ["SSD", "0.5 ms"], ["Disk", "10 ms"]] });
    }
}
