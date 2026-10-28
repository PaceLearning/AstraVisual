namespace AstraVisual.Sample;

/// <summary>
/// Puts the caption under the component it is about.
/// </summary>
public sealed class CaptionSpecPlace : SpecPlace<CaptionSpec>
{
    /// <summary>Marks where the caption is anchored and on which side.</summary>
    public CaptionSpecPlace()
    {
        Near(caption => caption.At, Side.Below);
    }
}
