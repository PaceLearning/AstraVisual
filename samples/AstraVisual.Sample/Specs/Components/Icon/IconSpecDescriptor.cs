namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an icon is for and what its fields mean.
/// </summary>
public sealed class IconSpecDescriptor : SpecDescriptor<IconSpec>
{
    /// <summary>Describes the icon and gives an example.</summary>
    public IconSpecDescriptor()
    {
        Describe("A simple line drawing of a thing, such as a server, a cloud or a padlock, with a short label under it. Drawn in its colour. Default size 120 by 120. Lines meet its box.");
        Field(icon => icon.Icon, "Which picture.");
        Field(icon => icon.Label, "A short label under the picture, such as API. At most 30 characters.");
        Example(new IconSpec { Id = "api", At = new Point(400, 60), Icon = IconKind.Cloud, Label = "API", Colour = Palette.Teal });
    }
}
