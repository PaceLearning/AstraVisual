namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a punnett is for and what its fields mean.
/// </summary>
public sealed class PunnettSpecDescriptor : SpecDescriptor<PunnettSpec>
{
    /// <summary>Describes the punnett and gives an example.</summary>
    public PunnettSpecDescriptor()
    {
        Describe("A Punnett square in its colour: the gametes of one parent in small circles along the top and the other's down the side, and a cell for each pair that starts empty (a dotted box) and fills in with the offspring's genotype, capital first (b from the top and B from the side give Bb), tinted in the square's colour when it has a capital (the dominant trait shows) and in the recessive colour (gray unless given) when it has none, so the 3 to 1 pattern shows as colour. Default size 260 by 260 for 2 by 2; 4 by 4 wants 420 by 420. A state can pick cells by number, counting from 1 across the first row then the second (a 2 by 2 is 1 2 / 3 4): picked cells fill in, so pick [1], then [1, 2], then [1, 2, 3] to fill it progressively. With filled true every cell shows from the start and a pick brightens the picked cells and dims the rest.");
        Field(punnett => punnett.Top, "The gametes along the top, one parent: 2 or 4 items, each at most 4 characters, such as [\"B\", \"b\"].");
        Field(punnett => punnett.Side, "The gametes down the side, the other parent: as many as the top, each at most 4 characters.");
        Field(punnett => punnett.TopLabel, "The parent along the top, such as Father Bb. At most 20 characters.");
        Field(punnett => punnett.SideLabel, "The parent down the side, such as Mother Bb. At most 20 characters.");
        Field(punnett => punnett.Filled, "true to show every cell from the start, for a square used as a reference.");
        Field(punnett => punnett.Recessive, "The fill of cells with no capital letter, a palette name; gray when left out. Give the recessive trait's colour, such as yellow for pale moths, so the square matches the population beside it. The square's own colour stays the grid and the dominant fill.");
        Example(new PunnettSpec { Id = "cross", At = new Point(500, 120), Top = ["B", "b"], Side = ["B", "b"], TopLabel = "Father Bb", SideLabel = "Mother Bb", Colour = Palette.Teal });
    }
}
