namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a dna is for and what its fields mean.
/// </summary>
public sealed class DnaSpecDescriptor : SpecDescriptor<DnaSpec>
{
    /// <summary>Describes the dna and gives an example.</summary>
    public DnaSpecDescriptor()
    {
        Describe("A flat ladder of DNA, or one strand of RNA, with real bases to read: rails in its colour with 5' and 3' at the ends, and a bar per base coloured the same everywhere (A green, T red, U red, C blue, G orange) with its letter in it; the complement is filled in for DNA. Default size 420 by 110, about 34 units per base: size the box to 34 times the length plus 20 wide, and 70 high for RNA. A state can pick bases by number, counting from 1 at the left, and can unzip it from a base onwards.");
        Field(dna => dna.Sequence, "The top strand, letters A C G T, or A C G U for RNA. From 1 to 24 characters.");
        Field(dna => dna.Kind, "dna draws two rails with the complement filled in; rna draws one rail. Without one, dna.");
        Field(dna => dna.Show, "both letters both strands; top letters only the top strand and draws the bottom bars as empty dotted stubs, for a \"what pairs with this?\" state. Without one, both. DNA only.");
        Field(dna => dna.Codons, "true to group bases in threes with a small gap and a codon number under each group.");
        Field(dna => dna.Label, "A name under the ladder, such as a gene. At most 40 characters.");
        Example(new DnaSpec { Id = "gene", At = new Point(100, 200), Size = new Size(430, 110), Sequence = "ATGGCATTCGAA", Codons = true, Label = "a gene", Colour = Palette.Violet });
    }
}
