namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an unzip is for and what its fields mean.
/// </summary>
public sealed class UnzipSpecDescriptor : SpecDescriptor<UnzipSpec>
{
    /// <summary>Describes the unzip and gives an example.</summary>
    public UnzipSpecDescriptor()
    {
        Describe("Pulls a DNA ladder apart from a base onwards while the state plays, the rails parting like a fork opening from the left, and closes it again when the state ends: the replication fork, or a gene opening before transcription. Only a dna component.");
        Field(unzip => unzip.Component, "The id of the dna that opens.");
        Field(unzip => unzip.From, "The first base that separates, counting from 1 at the left; everything from it to the right opens. Without one, 1, so the whole ladder opens.");
        Example(new UnzipSpec { Component = "gene", From = 4 });
    }
}
