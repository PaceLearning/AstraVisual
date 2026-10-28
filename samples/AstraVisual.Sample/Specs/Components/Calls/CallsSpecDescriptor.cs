namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a call stack is for and what its fields mean.
/// </summary>
public sealed class CallsSpecDescriptor : SpecDescriptor<CallsSpec>
{
    /// <summary>Describes the call stack and gives an example.</summary>
    public CallsSpecDescriptor()
    {
        Describe("A call stack: a pile of frames growing upward, each the function's name, the line it is on and its locals, the top one filled in the stack's colour, with a green tag on a frame that is about to return. Default size 260 by 240; about 52 units per frame with locals, 36 without, plus 24 for the label. A state sets the whole stack with a frames action: frames are matched with the state before by key where both have one, else by name from the bottom, so new frames slide in, gone ones slide out (give each call a key in recursion, where one function is called many times), a kept frame's changed line or local flashes, and a gone frame's returns tag drops onto the frame below it, the caller. A state can also pick frames out of it, tint frames by state (fill, ring or faint) and badge frames with a short value before the name, all counting from 1 at the bottom. Without an outline.");
        Field(calls => calls.Frames, "The frames shown when no state sets them, the first call (such as main) first, each { \"name\": ..., \"key\": ..., \"line\": ..., \"vars\": [ { \"name\": ..., \"value\": ... } ], \"returns\": ... }: the function's name (at most 24 characters); key, which call this is (1 to 12 characters, unique in the stack, such as f2a), left out when frames can be told apart by name; line, the line the frame is on (1 to 999), for a waiting frame the line where it called the frame above and will carry on, shown as a muted @4 beside the name; its locals, at most 4, each value at most 16 characters, left out when it has none; what it is about to return (at most 16 characters), left out while it runs. At most 8; without any, an empty stack.");
        Field(calls => calls.Label, "A name above the pile, such as call stack. At most 40 characters.");
        Example(new CallsSpec { Id = "stack", At = new Point(980, 80), Size = new Size(260, 300), Label = "call stack", Colour = Palette.Teal, Frames = [new CallFrame { Name = "main", Line = 8 }] });
    }
}
