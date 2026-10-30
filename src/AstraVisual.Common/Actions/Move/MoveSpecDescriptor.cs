namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a move is for and what its fields mean.
/// </summary>
public sealed class MoveSpecDescriptor : SpecDescriptor<MoveSpec>
{
    /// <summary>Describes the move and gives an example.</summary>
    public MoveSpecDescriptor()
    {
        Describe("Slides a component from where it sits to another place while the state plays, through bends if it has any, once or over and over: a molecule crossing a membrane, blood going round a loop, an atom changing partners. It goes back where it was when the state ends. Only the component's words move: use it on components without an outline (text, tag, icon, sticker, person, note and the like), since the outline the board draws and any lines on the component stay put. The component needs an \"at\".");
        Field(move => move.Component, "The id of the component that moves.");
        Field(move => move.To, "Where the component's top left corner ends up.");
        Field(move => move.Via, "The points the path bends through on the way, in order. At most 6; without any, a straight slide.");
        Field(move => move.Seconds, "How long one trip takes, in seconds, from 0.3 to 10; without one, 1.6.");
        Field(move => move.Repeat, "true to play the trip again and again while the state plays, snapping back to the start each time, such as round a loop that ends where it started.");
        Example(new MoveSpec { Component = "glucose", To = new Point(720, 235), Seconds = 2 });
    }
}
