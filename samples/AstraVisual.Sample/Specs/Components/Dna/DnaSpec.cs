using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The ladder picture of DNA, or a single strand of RNA, with real bases a learner can read: pairing, the order as
/// information, the template for replication, the T to U change, codons for translation.
/// </summary>
public sealed record DnaSpec : ComponentSpec
{
    /// <summary>The size a dna takes when it gives none, in board units; about 34 units per base.</summary>
    public static readonly Size DefaultSize = new(420, 110);

    /// <summary>The top strand, letters A C G T, or A C G U for RNA. From 1 to 24 characters.</summary>
    public required string Sequence { get; init; }

    /// <summary>Whether it is DNA (two rails, complement filled in) or RNA (one rail); without one, DNA.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public DnaKind Kind { get; init; }

    /// <summary>Whether both strands are lettered or only the top one, with empty stubs below; without one, both. DNA only.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public DnaShow Show { get; init; }

    /// <summary>Whether bases are grouped in threes with a small gap and a codon number under each group.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Codons { get; init; }

    /// <summary>A name under the ladder, such as a gene. At most 40 characters.</summary>
    public string? Label { get; init; }
}
