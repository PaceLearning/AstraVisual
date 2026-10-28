namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a molecule is for and what its fields mean.
/// </summary>
public sealed class MoleculeSpecDescriptor : SpecDescriptor<MoleculeSpec>
{
    /// <summary>Describes the molecule and gives an example.</summary>
    public MoleculeSpecDescriptor()
    {
        Describe("The particle picture of a compound: atoms as circles with their symbol, filled by element (H gray, C ink, N blue, O red, F and Cl green, S yellow, P orange, Na and K violet, Mg and Ca teal, anything else in the molecule's colour), bonds as sticks between them, single, double or triple, flat, wedged or dashed for shape, with lone pairs as dots and charges as small badges. Default size 240 by 200; the drawing keeps its proportions inside the box and the label sits under it. A state can pick atoms by position, counting from 1: a picked atom gets an accent ring and bonds between two picked atoms go accent.");
        Field(molecule => molecule.Atoms, "The atoms, 1 to 30, each { \"element\": \"O\", \"x\": 50, \"y\": 40, \"charge\": \"-\", \"lonepairs\": 2 } with x and y from 0 to 100 as a percent of the box, charge optional (at most 3 characters) and lonepairs optional (0 to 4). Keep atoms about 25 apart so the circles do not touch.");
        Field(molecule => molecule.Bonds, "The bonds, at most 40, each { \"from\": 1, \"to\": 2, \"order\": 2, \"style\": \"wedge\" } with from and to counting the atoms from 1 and different, order optional (1 to 3, 1 when left out) and style optional (plain, wedge or dash, plain when left out). Wedge and dash widen toward the second atom.");
        Field(molecule => molecule.Skeletal, "Whether carbons are drawn as bare vertices and hydrogens on carbon are hidden, the way organic chains are drawn; false when left out.");
        Field(molecule => molecule.Label, "A name under the drawing, such as water, bent. At most 40 characters.");
        Example(new MoleculeSpec { Id = "water", At = new Point(1000, 330), Size = new Size(200, 190), Atoms = [new MoleculeAtom { Element = "O", X = 50, Y = 40, Lonepairs = 2 }, new MoleculeAtom { Element = "H", X = 25, Y = 70 }, new MoleculeAtom { Element = "H", X = 75, Y = 70 }], Bonds = [new MoleculeBond { From = 1, To = 2 }, new MoleculeBond { From = 1, To = 3 }], Label = "water, bent", Colour = Palette.Blue });
    }
}
