namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a question is for and what it raises.
/// </summary>
public sealed class ChooseSpecDescriptor : SpecDescriptor<ChooseSpec>
{
    /// <summary>Describes the question and gives an example.</summary>
    public ChooseSpecDescriptor()
    {
        Describe("A small question beside a component, with two to four buttons. Give it an id and listen for answered from that id; the reader can answer once.");
        Field(choose => choose.At, "Where the question shows: beside a component, such as \"cache\".");
        Field(choose => choose.Text, "The question. At most 120 characters.");
        Field(choose => choose.Options, "The buttons, in order, two to four, each at most 30 characters. The answered event carries the pressed one's words.");
        Example(new ChooseSpec { At = new Anchor.OnComponent("cache"), Text = "The cache has no copy. What now?", Options = ["Ask the database", "Ask again later"] });
    }
}
