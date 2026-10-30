namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a shake is for and what its fields mean.
/// </summary>
public sealed class ShakeSpecDescriptor : SpecDescriptor<ShakeSpec>
{
    /// <summary>Describes the shake and gives an example.</summary>
    public ShakeSpecDescriptor()
    {
        Describe("Shakes components from side to side once when the state starts, as if saying no: an error, a refusal, a miss. Any component but an arrow, a line, a link, a stroke or a note.");
        Field(shake => shake.Components, "The ids of the components to shake, at least one.");
        Example(new ShakeSpec { Components = ["cache"] });
    }
}
