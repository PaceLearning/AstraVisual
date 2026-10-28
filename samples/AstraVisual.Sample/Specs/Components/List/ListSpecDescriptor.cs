namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a list is for and what its fields mean.
/// </summary>
public sealed class ListSpecDescriptor : SpecDescriptor<ListSpec>
{
    /// <summary>Describes the list and gives an example.</summary>
    public ListSpecDescriptor()
    {
        Describe("A few short points one under another, with bullets or numbers, and a title above them. Default size 240 by 180; about 26 units per item. A state can pick items out of it by number, counting from 1.");
        Field(list => list.Title, "The title above the points, such as Ingredients. At most 40 characters.");
        Field(list => list.Items, "The points, each a short line. At most 12, each at most 80 characters.");
        Field(list => list.Numbered, "true for numbers instead of bullets.");
        Example(new ListSpec { Id = "request", At = new Point(980, 40), Title = "On every request", Items = ["Look in the cache", "Miss? Read the database", "Keep a copy"], Numbered = true });
    }
}
