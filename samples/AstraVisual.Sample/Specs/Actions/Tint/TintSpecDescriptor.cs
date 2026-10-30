using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a tint is for and what its fields mean.
/// </summary>
public sealed class TintSpecDescriptor : SpecDescriptor<TintSpec>
{
    /// <summary>Describes the tint and gives an example.</summary>
    public TintSpecDescriptor()
    {
        Describe("Colours some parts of a component by what they are while the state plays, so several kinds read at a glance: calls waiting (orange ring), returned (green fill) or redone (red faint), cells compared or sorted, graph nodes seen or done, the code lines where waiting calls are paused. On a tree, a chain or an array the node or cell takes the look in place of a pick's fill, while the pick's order badge and pulse stay; on code a tinted line gets a band at its left (ring), a background (fill) or dimmed text (faint), under a pick's tint so the picked line still reads first; on a vars table the row takes the look, on a call stack the frame. A part whose tint changed from the state before cross fades into the new one. Several tints on one component in one state add up, the later winning on a part they share. Give every tint the state wants on every state. Only a tree, a chain, an array, a code box, a vars table or a call stack.");
        Field(tint => tint.Component, "The id of the tree, chain, array, code, vars or calls.");
        Field(tint => tint.Positions, "Which parts, counting from 1 as a pick does: tree nodes in level order, chain nodes from the head, array cells from the left or top, code lines by number, vars rows from the top, call stack frames from the bottom. At least 1, at most 16. A position the component does not have is ignored.");
        Field(tint => tint.Colour, "One of the palette names, such as green.");
        Field(tint => tint.Look, "fill (the part filled in the colour's light fill, its text in the colour), ring (only its outline, or a band at its left edge, in the colour and thicker) or faint (the part drawn faint in the colour, for wasted or discarded); without one, fill.");
        Example(new TintSpec { Component = "calltree", Positions = [8, 9], Colour = Palette.Green, Look = TintLook.Fill });
    }
}
