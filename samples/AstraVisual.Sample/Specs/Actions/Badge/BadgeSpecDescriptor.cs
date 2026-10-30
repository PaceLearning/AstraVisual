using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a badge is for and what its fields mean.
/// </summary>
public sealed class BadgeSpecDescriptor : SpecDescriptor<BadgeSpec>
{
    /// <summary>Describes the badge and gives an example.</summary>
    public BadgeSpecDescriptor()
    {
        Describe("Writes a few characters on some parts of a component while the state plays, without replacing each part's own text: the value each call returned on its node of a call tree, a comparison count on a cell, seen on a graph node, a distance, a memo hit. Each is a small rounded tag in the mono font: on a tree below right of the node (a pick's badge is above right), on a chain or an array under the value inside the cell, on a call stack at the left of the frame's name (what it returns is on the right). A badge that was not there in the state before pops in, and one whose text changed flashes. Several badges on one component in one state add up, so two actions in different colours both show; on a part badged twice the later wins. Give every badge the state wants on every state. Only a tree, a chain, an array or a call stack.");
        Field(badge => badge.Component, "The id of the tree, chain, array or calls.");
        Field(badge => badge.Badges, "The badges, each { \"part\": ..., \"text\": ... }: the part counting from 1 as a pick does (tree nodes in level order, chain nodes from the head, array cells from the left or top, call stack frames from the bottom) and the text, 1 to 6 characters. At least 1, at most 16, each part once. A part the component does not have is ignored.");
        Field(badge => badge.Colour, "One of the palette names for every badge of this action, such as green; without one, the accent.");
        Example(new BadgeSpec { Component = "calltree", Colour = Palette.Green, Badges = [new PartBadge { Part = 8, Text = "1" }, new PartBadge { Part = 9, Text = "0" }, new PartBadge { Part = 4, Text = "1" }] });
    }
}
