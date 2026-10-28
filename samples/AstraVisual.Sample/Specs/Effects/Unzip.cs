namespace AstraVisual.Sample;

/// <summary>
/// Pulls a DNA ladder apart from one base onwards while its state plays, the way helicase opens a replication fork,
/// and lets it close again when the state ends. Only a dna component reacts.
/// </summary>
/// <param name="From">The first base that separates, counting from 1 at the left; every base from it to the right opens.</param>
public sealed record Unzip(int From) : Effect;
