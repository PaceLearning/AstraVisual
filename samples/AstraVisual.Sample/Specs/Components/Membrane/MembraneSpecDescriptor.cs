using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a membrane is for and what its fields mean.
/// </summary>
public sealed class MembraneSpecDescriptor : SpecDescriptor<MembraneSpec>
{
    /// <summary>Describes the membrane and gives an example.</summary>
    public MembraneSpecDescriptor()
    {
        Describe("The phospholipid bilayer as a wall between two sides: two rows of round heads in its colour (yellow by convention) with tails pointing to the middle, and proteins set into it. Default size 80 by 400 for vertical; give 400 by 80 for horizontal. The channels sit evenly along the length: channel i of n is centred at the start plus i / (n + 1) of the length and takes a 40 unit gap, so a vertical membrane at y 80 with height 540 and two channels has gaps centred at y 260 and y 440, which a move can aim through. A state can pick channels by number, counting from 1, which draws them open.");
        Field(membrane => membrane.Direction, "Which way the wall runs: vertical (top to bottom) or horizontal. Without one, vertical.");
        Field(membrane => membrane.Channels, "The proteins set into the wall, in the order a pick counts them, at most 4, each { \"kind\": channel, pump or carrier, \"label\": a name of at most 24 characters }. A channel is teal, a pump violet with an ATP tag at its inner end, a carrier blue.");
        Field(membrane => membrane.Label, "A name at the start of the wall (above a vertical one, left of a horizontal one), such as cell membrane. At most 40 characters.");
        Example(new MembraneSpec { Id = "membrane", At = new Point(600, 80), Size = new Size(80, 540), Colour = Palette.Yellow, Channels = [new MembraneChannel { Kind = MembraneChannelKind.Channel, Label = "glucose channel" }, new MembraneChannel { Kind = MembraneChannelKind.Pump, Label = "sodium pump" }] });
    }
}
