namespace AstraVisual.Common;

/// <summary>
/// Tells the AI what a banner is for and what its fields mean.
/// </summary>
public sealed class BannerSpecDescriptor : SpecDescriptor<BannerSpec>
{
    /// <summary>Describes the banner and gives an example.</summary>
    public BannerSpecDescriptor()
    {
        Describe("Big words that show above a component, or at a place, while its state plays, for the state's one point. It fits its text, up to 480 units wide.");
        Field(banner => banner.At, "Where the banner shows: above a component, such as \"cache\", or at a place.");
        Field(banner => banner.Text, "What the banner says, in a few big words. At most 60 characters.");
        Example(new BannerSpec { At = new Anchor.AtPoint(new Point(400, 20)), Text = "Memory first, disk last" });
    }
}
