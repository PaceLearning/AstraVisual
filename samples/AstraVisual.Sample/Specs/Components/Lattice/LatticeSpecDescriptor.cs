namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a lattice is for and what its fields mean.
/// </summary>
public sealed class LatticeSpecDescriptor : SpecDescriptor<LatticeSpec>
{
    /// <summary>Describes the lattice and gives an example.</summary>
    public LatticeSpecDescriptor()
    {
        Describe("A giant ionic structure: a grid of positive and negative ions alternating like a chessboard, starting with a cation at the top left, so the learner sees there is no pair inside salt and each ion is pulled from every side. Only one to one lattices are drawn (NaCl, MgO, LiF). Each ion is a circle filled in its colour's light fill with its sign in the middle (+, 2+, -, 2-); anions are 1.5 times the radius of cations, sized so neighbours just touch and the grid fills the box above the label. No outline is drawn. Default size 300 by 200; the grid keeps a narrow strip at the right free for the thermometer. A state can pick ions by position, counting row by row from the top left (in a 4 by 6 grid, 9 is row 2, column 3): the picked ion gets a thick accent ring and short accent arrows from each of its up to four neighbours point at it, the pulls that hold it. A state can heat it: the level makes the ions jiggle in place (0 still, 50 about 1 to 2 px, 100 about 6 px) and a thermometer shows at the right edge; with state liquid the ions leave their places and drift in the lower two thirds under a surface line, still roughly alternating, and with state gas they fly about the box. The heat lasts while its board state plays.");
        Field(lattice => lattice.Cation, "The positive ion in formula notation, a charge after a caret: Na^+, Mg^2+. At most 8 characters. Its sign is drawn in each cation.");
        Field(lattice => lattice.Anion, "The negative ion in formula notation, a charge after a caret: Cl^-, O^2-. At most 8 characters. Its sign is drawn in each anion.");
        Field(lattice => lattice.Rows, "How many rows of ions, from 2 to 8.");
        Field(lattice => lattice.Columns, "How many columns of ions, from 2 to 10.");
        Field(lattice => lattice.Other, "The colour of the anions; green when left out. The cations take the component's colour.");
        Field(lattice => lattice.Label, "A name under the grid, such as salt, a giant lattice. At most 40 characters.");
        Example(new LatticeSpec { Id = "crystal", At = new Point(40, 560), Size = new Size(280, 170), Cation = "Na^+", Anion = "Cl^-", Rows = 4, Columns = 6, Label = "salt, a giant lattice", Colour = Palette.Violet, Other = Palette.Green });
    }
}
