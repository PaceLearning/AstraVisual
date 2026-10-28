namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a quote is for and what its fields mean.
/// </summary>
public sealed class QuoteSpecDescriptor : SpecDescriptor<QuoteSpec>
{
    /// <summary>Describes the quote and gives an example.</summary>
    public QuoteSpecDescriptor()
    {
        Describe("Someone's words, set off with a big quotation mark in its colour and who said them under. Default size 320 by 140.");
        Field(quote => quote.Text, "The words quoted. At most 240 characters.");
        Field(quote => quote.Author, "Who said them, such as Phil Karlton. At most 60 characters.");
        Example(new QuoteSpec { Id = "hard", At = new Point(60, 480), Text = "There are only two hard things in computer science: cache invalidation and naming things.", Author = "Phil Karlton", Colour = Palette.Violet });
    }
}
