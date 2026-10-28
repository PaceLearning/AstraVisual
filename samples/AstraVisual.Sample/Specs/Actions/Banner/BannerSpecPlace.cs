namespace AstraVisual.Sample;

/// <summary>
/// Puts the banner above the component it is about.
/// </summary>
public sealed class BannerSpecPlace : SpecPlace<BannerSpec>
{
    /// <summary>Marks where the banner is anchored and on which side.</summary>
    public BannerSpecPlace()
    {
        Near(banner => banner.At, Side.Above);
    }
}
