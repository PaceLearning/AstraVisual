using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a pointer is for and what its fields mean.
/// </summary>
public sealed class PointerSpecDescriptor : SpecDescriptor<PointerSpec>
{
    /// <summary>Describes the pointer and gives an example.</summary>
    public PointerSpecDescriptor()
    {
        Describe("Holds named pointers over the parts of an array, a chain or a tree while the state plays: i and j over an array, lo, mid and hi in a binary search, cur walking a linked list, a name over a node of a tree. Each is its name with a short arrow at its part; a pointer that was at another index in the state before slides to the new one, so give every pointer the state wants shown on every state. Only an array, a chain or a tree.");
        Field(pointer => pointer.Component, "The id of the array, chain or tree the pointers are over.");
        Field(pointer => pointer.Pointers, "The pointers, each { \"name\": ..., \"index\": ..., \"colour\": ... }: the name shown (at most 8 characters); the index counted as the piece shows it, from 0 for an array or a chain, where -1 and the item count sit just outside the ends, and from 1 in level order for a tree; the colour one of the palette names, or left out for the accent. At most 4.");
        Example(new PointerSpec { Component = "a", Pointers = [new PointerAt { Name = "lo", Index = 5 }, new PointerAt { Name = "mid", Index = 7, Colour = Palette.Violet }, new PointerAt { Name = "hi", Index = 9 }] });
    }
}
