namespace AstraVisual.Sample;

/// <summary>
/// Darkens or lightens a component's ground while the state plays, such as bark blackened by soot: the environment
/// that selection is relative to. Only a population with a ground reacts.
/// </summary>
public sealed record ToneSpec : StepActionSpec
{
    /// <summary>The id of the component whose ground changes, such as moths.</summary>
    public required string Component { get; init; }

    /// <summary>How dark the ground is, from 0 the palest to 100 the darkest.</summary>
    public required int Value { get; init; }
}
