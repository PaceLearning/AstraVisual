namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a mark is for and what its fields mean.
/// </summary>
public sealed class MarkSpecDescriptor : SpecDescriptor<MarkSpec>
{
    /// <summary>Describes the mark and gives an example.</summary>
    public MarkSpecDescriptor()
    {
        Describe("Pins a badge on components' top right corner while the state plays: a green tick, a red cross, a blue question mark, a yellow star or an orange warning sign. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(mark => mark.Components, "The ids of the components to badge, at least one.");
        Field(mark => mark.Kind, "Which badge: check, cross, question, star or warning.");
        Example(new MarkSpec { Components = ["cache"], Kind = MarkKind.Check });
    }
}
