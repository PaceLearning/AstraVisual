namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a cell is for and what its fields mean.
/// </summary>
public sealed class CellSpecDescriptor : SpecDescriptor<CellSpec>
{
    /// <summary>Describes the cell and gives an example.</summary>
    public CellSpecDescriptor()
    {
        Describe("A cell drawn in its colour with its organelles in fixed places, each in its textbook tint (nucleus violet, mitochondrion orange, chloroplast green, ribosome ink, er teal, golgi pink, vacuole blue, lysosome red, dna violet). Default size 360 by 300; a bacterium looks right at 240 by 140. A state can pick parts out of it by number, counting from 1 in the order of parts: picked parts brighten and show their name, the rest fade. It does not move.");
        Field(cell => cell.Kind, "What kind of cell: animal (a soft blob), plant (a rounded box) or bacterium (a capsule).");
        Field(cell => cell.Parts, "Which parts are drawn, in the order a pick counts them, from 1 to 12 with no repeats: membrane, wall, cytoplasm, nucleus, dna, nucleolus, mitochondrion, chloroplast, ribosome, er, golgi, vacuole, lysosome, flagellum. Wall and chloroplast only in a plant; vacuole in a plant (large) or an animal (small); nucleus, nucleolus, er, golgi, mitochondrion, lysosome not in a bacterium; flagellum only in a bacterium; dna in any (inside the nucleus, or a loop in a bacterium).");
        Field(cell => cell.Named, "true to show every part's name all the time; otherwise a name shows only while its part is picked.");
        Field(cell => cell.Label, "A name under the cell, such as a leaf cell. At most 40 characters.");
        Field(cell => cell.Phase, "The state of mitosis the chromosomes are drawn in: interphase (a tangle), prophase (four X shapes), metaphase (in a line across the middle), anaphase (halves pulled to the ends), telophase (two nuclei and a pinch). Without one, no chromosomes. Use one cell per phase for a filmstrip.");
        Example(new CellSpec { Id = "plant", At = new Point(520, 80), Kind = CellKind.Plant, Parts = [CellPart.Wall, CellPart.Membrane, CellPart.Nucleus, CellPart.Chloroplast, CellPart.Mitochondrion, CellPart.Vacuole, CellPart.Ribosome], Label = "a leaf cell", Colour = Palette.Green });
    }
}
