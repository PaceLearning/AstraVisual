namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a callout is for and what its fields mean.
/// </summary>
public sealed class CalloutSpecDescriptor : SpecDescriptor<CalloutSpec>
{
    /// <summary>Describes the callout and gives an example.</summary>
    public CalloutSpecDescriptor()
    {
        Describe("A remark in a tinted box with a picture at its left: an info, a tip, a warning, a danger or a question, each in its own colour. Default size 300 by 100. Its own colour is ignored; the kind picks it.");
        Field(callout => callout.Kind, "What kind of remark; without one, info.");
        Field(callout => callout.Text, "What the callout says. At most 200 characters.");
        Example(new CalloutSpec { Id = "stale", At = new Point(520, 460), Kind = CalloutKind.Warning, Text = "A cache can hand back old data. Give every entry a time to live." });
    }
}
