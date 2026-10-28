namespace AstraVisual.Sample;

/// <summary>
/// Pulls a DNA ladder apart from a base onwards while the state plays: the replication fork, or a gene opening before
/// transcription. Only a dna component reacts.
/// </summary>
public sealed record UnzipSpec : StepActionSpec
{
    /// <summary>The id of the dna that opens, such as gene.</summary>
    public required string Component { get; init; }

    /// <summary>The first base that separates, counting from 1 at the left; without one, 1, so the whole ladder opens.</summary>
    public int? From { get; init; }
}
