namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an equation is for and what its fields mean.
/// </summary>
public sealed class EquationSpecDescriptor : SpecDescriptor<EquationSpec>
{
    /// <summary>Describes the equation and gives an example.</summary>
    public EquationSpecDescriptor()
    {
        Describe("The symbol picture of a reaction: reactants, an arrow and products in one row in the hand font, with the coefficients in its colour and an optional tally under the row that counts the atoms of each element on each side, green when the sides agree and red when not. Default size 700 by 120, or 700 by 200 with the tally. A formula is at most 20 characters of element symbols with counts (CH4, (NH4)2SO4), an optional charge after a caret (Na^+, SO4^2-, e^- for an electron) and an optional state at the end ((s), (l), (g), (aq)); counts show as subscripts, the charge as a superscript. A state can pick terms by position, counting reactants then products from 1, and can balance it by giving new coefficients, which pop in while the tally recounts. The equation keeps the last balanced coefficients until another balance arrives, even after that state ends.");
        Field(equation => equation.Reactants, "The terms on the left, 1 to 6, each { \"formula\": \"O2\", \"coefficient\": 2 } with the coefficient optional, 1 to 20, 1 when left out.");
        Field(equation => equation.Products, "The terms on the right, 1 to 6, the same shape.");
        Field(equation => equation.Reversible, "Whether the arrow is two half arrows, for equilibrium; false when left out.");
        Field(equation => equation.Tally, "Whether the count of atoms per element on each side shows under the row; false when left out. Electrons and charges are not counted.");
        Field(equation => equation.Label, "A name under the equation, such as combustion. At most 40 characters.");
        Example(new EquationSpec { Id = "burn", At = new Point(150, 70), Size = new Size(1000, 220), Reactants = [new EquationTerm { Formula = "CH4" }, new EquationTerm { Formula = "O2" }], Products = [new EquationTerm { Formula = "CO2" }, new EquationTerm { Formula = "H2O" }], Tally = true, Colour = Palette.Ink });
    }
}
