namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a reveal is for and what its fields mean.
/// </summary>
public sealed class RevealSpecDescriptor : SpecDescriptor<RevealSpec>
{
    /// <summary>Describes the reveal and gives an example.</summary>
    public RevealSpecDescriptor()
    {
        Describe("Says which parts of a tree, a chain or an array are there while the state plays, for a structure that grows: the calls made so far in a call tree, a linked list before and after an insert, a tree built by inserts, a filling queue. The parts keep their places, so nothing jumps as parts appear: a tree node not listed is not drawn and neither is the edge into it; a chain node not listed is not drawn and the arrow before it runs across the gap to the next shown node; an array cell not listed is an empty dashed slot with its index under it. A part that was not shown in the state before fades in, and a tree edge draws itself from the parent. A state without a reveal shows every part, so a growing structure needs a reveal on every state until it is whole. Several reveals on one component in one state add up. Only a tree, a chain or an array.");
        Field(reveal => reveal.Component, "The id of the tree, chain or array.");
        Field(reveal => reveal.Positions, "The parts that are there, counting from 1 as a pick does: tree nodes in level order, chain nodes from the head, array cells from the left or top. May be empty, for nothing there yet but the label. At most 16. A position the component does not have is ignored.");
        Field(reveal => reveal.Ghost, "true to draw the parts not listed faint and dashed, for \"these are coming\", instead of leaving them out; without one, false.");
        Example(new RevealSpec { Component = "calltree", Positions = [1, 2, 4, 8, 9] });
    }
}
