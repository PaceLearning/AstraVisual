namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a sticky note is for and what its fields mean.
/// </summary>
public sealed class NoteSpecDescriptor : SpecDescriptor<NoteSpec>
{
    /// <summary>Describes the note and gives an example.</summary>
    public NoteSpecDescriptor()
    {
        Describe("A sticky note with a few lines written on it, filled yellow unless it has a colour. Default size 160 by 160. A person can close it down to a tab.");
        Field(note => note.Text, "What the note says, with line breaks if it needs them. At most 200 characters.");
        Field(note => note.Closed, "Whether the note is closed down to a tab, 150 by 40; leave it out for an open note.");
        Field(note => note.OpenSize, "The size a closed note opens back to; only for a closed note.");
        Example(new NoteSpec { Id = "why", At = new Point(340, 40), Text = "Why not cache this?", Colour = Palette.Pink });
    }
}
