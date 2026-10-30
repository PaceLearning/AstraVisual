using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// Whether a strand is DNA, drawn as a ladder with its complement, or RNA, drawn as one rail.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<DnaKind>))]
public enum DnaKind
{
    /// <summary>Two rails with the complement filled in, letters A C G T.</summary>
    Dna,

    /// <summary>One rail, letters A C G U.</summary>
    Rna,
}
