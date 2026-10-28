namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a chain is for and what its fields mean.
/// </summary>
public sealed class ChainSpecDescriptor : SpecDescriptor<ChainSpec>
{
    /// <summary>Describes the chain and gives an example.</summary>
    public ChainSpecDescriptor()
    {
        Describe("Nodes joined by next pointers, drawn in its colour: each a box with its value and a pointer cell, an arrow from the pointer to the next node, the last pointing at nothing, and the index under each node counting from 0. A linked list, a git history, a queue of callbacks. Default size 480 by 110; about 60 units per node, with a band above the nodes for pointers. A state can pick nodes out of it (counting from 1 at the head), set node values (by the index under them, from 0) and hold pointers over it (by that index; -1 and the count sit just outside the ends). A reveal says which nodes are there yet (counting from 1 at the head): the nodes keep their slots, a node not revealed is left out and the arrow before it runs across the gap to the next revealed node, so a state before and a state after show an insert or a delete; a node just revealed fades in. A tint colours nodes by state (fill, ring or faint) in place of the pick's fill, and a badge writes a short value under a node's value. Without an outline.");
        Field(chain => chain.Items, "The node values in order from the head, as text; an empty node is \"\". At most 8, each at most 12 characters.");
        Field(chain => chain.Label, "A name above the nodes, such as head. At most 40 characters.");
        Field(chain => chain.End, "null to draw a null tag after the last node, none to draw nothing after it (a chain that goes on); without one, null.");
        Example(new ChainSpec { Id = "list", At = new Point(560, 420), Items = ["3", "7", "12", "20"], Label = "head", Colour = Palette.Green });
    }
}
