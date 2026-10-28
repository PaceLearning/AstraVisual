namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an image is for and what its fields mean.
/// </summary>
public sealed class ImageSpecDescriptor : SpecDescriptor<ImageSpec>
{
    /// <summary>Describes the image and gives an example.</summary>
    public ImageSpecDescriptor()
    {
        Describe("A picture from a web address, with a caption under it. Default size 240 by 180; give the box the picture's shape.");
        Field(image => image.Url, "Where the picture is: https://, http://, a data:image/ url, or / for a picture the app serves.");
        Field(image => image.Caption, "A short line under the picture. At most 80 characters.");
        Field(image => image.Fit, "How the picture fills its box: contain shows it whole, cover fills the box and cuts the edges; without one, contain.");
        Example(new ImageSpec { Id = "photo", At = new Point(700, 40), Url = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4a/Lunar_eclipse_2022_November_8.jpg/320px-Lunar_eclipse_2022_November_8.jpg", Caption = "A lunar eclipse" });
    }
}
