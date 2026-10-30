namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a card is for and what its fields mean.
/// </summary>
public sealed class CardSpecDescriptor : SpecDescriptor<CardSpec>
{
    /// <summary>Describes the card and gives an example.</summary>
    public CardSpecDescriptor()
    {
        Describe("A box standing for one thing, such as a browser, a server or a database. Default size 200 by 110; without \"at\", the board lays cards out in a row.");
        Field(card => card.Label, "The name on the card, such as Server. At most 30 characters.");
        Field(card => card.Detail, "A short second line under the name, such as Node.js on port 3000. At most 60 characters.");
        Example(new CardSpec { Id = "cache", At = new Point(520, 300), Label = "Cache", Detail = "Redis, in memory", Colour = Palette.Blue });
    }
}
