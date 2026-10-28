namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a dot and cross diagram is for and what its fields mean.
/// </summary>
public sealed class DotcrossSpecDescriptor : SpecDescriptor<DotcrossSpec>
{
    /// <summary>Describes the dot and cross diagram and gives an example.</summary>
    public DotcrossSpecDescriptor()
    {
        Describe("The dot and cross picture of covalent bonding: each atom's outer shell as a circle with its symbol in the middle, bonded atoms with their circles overlapping, and the shared pairs sitting in the overlap, one electron of each pair from each atom, so the learner sees each atom brought one and that a shared pair counts in both shells. An atom's other outer electrons sit on its circle in pairs, away from its bonds. Dots are in ink and crosses in the component's colour. No outline is drawn; the drawing keeps its proportions inside the box with the label under it. Default size 260 by 220. Place bonded atoms about 28 apart so their circles overlap (the circles grow a little, up to 22, so bonds up to 40 apart still overlap). A state can pick atoms by position, counting from 1: the picked circle goes accent and thicker, every electron inside it (its own and both of every shared pair it is in) goes accent, and a small badge beside it shows how many that is (8 for carbon in methane, 2 for each hydrogen). A state can join it (the join action): the atoms start apart with their own electrons and come together, the shared pairs forming in the overlaps.");
        Field(diagram => diagram.Atoms, "The atoms, 1 to 8, each { \"element\": \"C\", \"x\": 50, \"y\": 50, \"outer\": 4, \"cross\": true } with element a symbol of 1 or 2 characters, x and y from 0 to 100 as a percent of the box (the circle's centre), outer from 0 to 8 the atom's own outer electrons (hydrogen has 1, carbon 4, oxygen 6, chlorine 7), cross optional (true draws its electrons as crosses, false or left out as dots). Give the central atom cross true and the others dots, or the other way round.");
        Field(diagram => diagram.Bonds, "The bonds, at most 12, each { \"from\": 1, \"to\": 2, \"order\": 1 } with from and to counting the atoms from 1 and different, and order optional (1 to 3 shared pairs, 1 when left out). Each bond order takes one of each atom's outer electrons, so an atom's bond orders cannot add up to more than its outer.");
        Field(diagram => diagram.Label, "A name under the drawing, such as methane, dot and cross. At most 40 characters.");
        Example(new DotcrossSpec
        {
            Id = "sharing",
            At = new Point(720, 140),
            Size = new Size(300, 200),
            Atoms =
            [
                new DotcrossAtom { Element = "C", X = 50, Y = 50, Outer = 4, Cross = true },
                new DotcrossAtom { Element = "H", X = 50, Y = 22, Outer = 1 },
                new DotcrossAtom { Element = "H", X = 78, Y = 50, Outer = 1 },
                new DotcrossAtom { Element = "H", X = 50, Y = 78, Outer = 1 },
                new DotcrossAtom { Element = "H", X = 22, Y = 50, Outer = 1 },
            ],
            Bonds = [new DotcrossBond { From = 1, To = 2 }, new DotcrossBond { From = 1, To = 3 }, new DotcrossBond { From = 1, To = 4 }, new DotcrossBond { From = 1, To = 5 }],
            Label = "methane, dot and cross",
            Colour = Palette.Gray,
        });
    }
}
