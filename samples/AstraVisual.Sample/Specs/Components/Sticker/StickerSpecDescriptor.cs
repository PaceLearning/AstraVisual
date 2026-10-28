namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a sticker is for and what its fields mean.
/// </summary>
public sealed class StickerSpecDescriptor : SpecDescriptor<StickerSpec>
{
    /// <summary>Describes the sticker and gives an example.</summary>
    public StickerSpecDescriptor()
    {
        Describe("One big emoji stuck on the board, for a feeling or a thing with no other picture. It grows with its box. Default size 100 by 100.");
        Field(sticker => sticker.Emoji, "The emoji, such as a rocket. One emoji, or at most a few characters.");
        // The rocket, written as its code point so the source stays plain text.
        Example(new StickerSpec { Id = "launch", At = new Point(1100, 60), Emoji = "\U0001F680" });
    }
}
