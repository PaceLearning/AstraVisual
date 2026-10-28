namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a database is for and what its fields mean.
/// </summary>
public sealed class DatabaseSpecDescriptor : SpecDescriptor<DatabaseSpec>
{
    /// <summary>Describes the database and gives an example.</summary>
    public DatabaseSpecDescriptor()
    {
        Describe("A cylinder, the usual drawing of a database or any store of data, with a name on it. Drawn in its colour. Default size 160 by 150.");
        Field(database => database.Label, "The name on the cylinder, such as Orders. At most 30 characters.");
        Field(database => database.Detail, "A short second line under the name, such as Postgres. At most 60 characters.");
        Example(new DatabaseSpec { Id = "orders", At = new Point(900, 300), Label = "Orders", Detail = "Postgres", Colour = Palette.Blue });
    }
}
