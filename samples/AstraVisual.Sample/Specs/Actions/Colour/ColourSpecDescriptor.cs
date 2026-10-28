namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a colour action is for and what its fields mean.
/// </summary>
public sealed class ColourSpecDescriptor : SpecDescriptor<ColourSpec>
{
    /// <summary>Describes the colour action and gives an example.</summary>
    public ColourSpecDescriptor()
    {
        Describe("Draws components' outlines, or arrows, lines and strokes themselves, in another colour while the state plays: red for a wrong answer, green for a right one. A component with no outline, such as a molecule or a note, shows no change; use glow for those.");
        Field(colour => colour.Components, "The ids of the components to colour, at least one.");
        Field(colour => colour.Colour, "The colour to draw them in, such as red.");
        Example(new ColourSpec { Components = ["database"], Colour = Palette.Red });
    }
}
