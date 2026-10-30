namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a pick is for and what its fields mean.
/// </summary>
public sealed class PickSpecDescriptor : SpecDescriptor<PickSpec>
{
    /// <summary>Describes the pick and gives an example.</summary>
    public PickSpecDescriptor()
    {
        Describe("Picks out some parts of a component while the state plays, tinting them: lines of a code box, items of a list, layers of a stack, cells of an array, rows of a table, bars of a chart, rows of a vars table, frames of a call stack, nodes of a chain or a tree, terms of an equation, atoms of a molecule, shells of an atom, parts of an energy profile, organelles of a cell, channels of a membrane, bases of a dna strand, cells of a punnett square, atoms of a dot and cross diagram, ions of a lattice or points of a trend line. Each piece's description says what its parts are and in what order.");
        Field(pick => pick.Component, "The id of the component whose parts are picked.");
        Field(pick => pick.Positions, "Which parts, counting from 1 at the top or left, such as [2, 3].");
        Example(new PickSpec { Component = "lookup", Positions = [2, 3] });
    }
}
