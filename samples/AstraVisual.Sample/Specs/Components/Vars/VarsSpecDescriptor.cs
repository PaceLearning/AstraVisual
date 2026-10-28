namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a vars table is for and what its fields mean.
/// </summary>
public sealed class VarsSpecDescriptor : SpecDescriptor<VarsSpec>
{
    /// <summary>Describes the vars table and gives an example.</summary>
    public VarsSpecDescriptor()
    {
        Describe("The variables of a running program as a table of name, value and type, drawn with the values in its colour: the watch window of a debugger, the locals beside a call stack, the state of a trace. Default size 260 by 160; about 28 units per row plus 36 for the label and header. A state can set its values by name (the changed ones flash), pick rows out of it, counting from 1 at the top, and tint rows by that count in a colour (fill, ring for a band at the left, or faint), the tint taking the place of a pick's.");
        Field(vars => vars.Items, "The variables, each { \"name\": ..., \"value\": ..., \"type\": ... }: the name (at most 16 characters, unique), the value as text (at most 24 characters; \"\" means not yet assigned and shows a faint dash) and the type (at most 12 characters, left out when not worth showing; the type column only appears when some variable has one). At most 10.");
        Field(vars => vars.Label, "A name above the table, such as locals or watch. At most 40 characters.");
        Example(new VarsSpec { Id = "state", At = new Point(560, 300), Size = new Size(300, 170), Label = "locals", Colour = Palette.Orange, Items = [new Variable { Name = "lo", Value = "" }, new Variable { Name = "hi", Value = "" }, new Variable { Name = "mid", Value = "" }, new Variable { Name = "target", Value = "23", Type = "int" }] });
    }
}
