namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a pulse is for and what its fields mean.
/// </summary>
public sealed class PulseSpecDescriptor : SpecDescriptor<PulseSpec>
{
    /// <summary>Describes the pulse and gives an example.</summary>
    public PulseSpecDescriptor()
    {
        Describe("Makes components breathe, growing and shrinking a little over and over, while the state plays: something alive, busy or waiting. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(pulse => pulse.Components, "The ids of the components to pulse, at least one.");
        Example(new PulseSpec { Components = ["cache"] });
    }
}
