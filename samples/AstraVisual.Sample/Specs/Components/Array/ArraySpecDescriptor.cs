namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an array is for and what its fields mean.
/// </summary>
public sealed class ArraySpecDescriptor : SpecDescriptor<ArraySpec>
{
    /// <summary>Describes the array and gives an example.</summary>
    public ArraySpecDescriptor()
    {
        Describe("Cells in a row or a column with a value in each and its index under it, counting from 0, drawn in its colour: an array, a queue, a list in memory. Default size 320 by 110; about 50 units per cell, with a band of 24 before the cells for pointers. A state can pick cells out of it by position (counting from 1), set cell values (by the index under them, from 0) and hold named pointers over it (by that index; -1 and the count sit just outside the ends). A reveal says which cells hold something yet (counting from 1): a cell not revealed is an empty dashed slot with its index still under it, so a growing array or a filling queue keeps its shape, and a cell just revealed fades in. A tint colours cells by state (fill, ring or faint) in place of the pick's fill, such as compared, swapped and sorted, and a badge writes a short value under a cell's value.");
        Field(array => array.Items, "The values in the cells, in order, as text; an empty cell is \"\". At most 16, each at most 12 characters.");
        Field(array => array.Direction, "row for side by side, column for one under another; without one, a row.");
        Field(array => array.Label, "A name for the whole thing, such as queue. At most 40 characters.");
        Example(new ArraySpec { Id = "queue", At = new Point(500, 840), Items = ["42", "7", "19", "", ""], Label = "queue", Colour = Palette.Orange });
    }
}
