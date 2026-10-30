using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a frames action is for and what its fields mean.
/// </summary>
public sealed class FramesSpecDescriptor : SpecDescriptor<FramesSpec>
{
    /// <summary>Describes the frames action and gives an example.</summary>
    public FramesSpecDescriptor()
    {
        Describe("Sets the whole call stack a calls component shows while the state plays, bottom frame first. Frames are matched with the state before from the bottom, by key where both frames have one and by name otherwise: frames beyond the matched ones slide in, frames that are gone slide out, a gone frame's returns tag drops onto its caller, and a matched frame's changed line or local flashes. In recursion, give every call its own key, so a call that returns and a new call of the same function at the same height read as a pop and a push. Give the whole stack as it is during the state, since a state that gives none shows the spec's frames again. Only a calls.");
        Field(frames => frames.Component, "The id of the calls component.");
        Field(frames => frames.Frames, "The frames during the state, the first call (such as main) first, each { \"name\": ..., \"key\": ..., \"line\": ..., \"vars\": [ { \"name\": ..., \"value\": ... } ], \"returns\": ... }: the function's name (at most 24 characters); key, which call this is (1 to 12 characters, unique in the stack, such as f2a), left out when frames can be told apart by name; line, the line the frame is on (1 to 999), for a waiting frame the line where it called the frame above and will carry on, shown as a muted @4 beside the name; its locals, at most 4, each value at most 16 characters, left out when it has none; what it is about to return (at most 16 characters), left out while it is still running. At most 8 frames.");
        Example(new FramesSpec { Component = "stack", Frames = [new CallFrame { Name = "main", Line = 8 }, new CallFrame { Name = "fib", Key = "f4", Line = 4, Vars = [new NamedValue { Name = "n", Value = "4" }] }, new CallFrame { Name = "fib", Key = "f3", Line = 5, Vars = [new NamedValue { Name = "n", Value = "3" }, new NamedValue { Name = "a", Value = "1" }] }, new CallFrame { Name = "fib", Key = "f1b", Vars = [new NamedValue { Name = "n", Value = "1" }], Returns = "1" }] });
    }
}
