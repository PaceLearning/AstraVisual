namespace AstraVisual.Common;

/// <summary>
/// Draws components' outlines, or lines themselves, in another colour while the state plays, such as red for a wrong
/// answer.
/// </summary>
public sealed record ColourSpec : StepActionSpec
{
    /// <summary>The ids of the components to colour, such as database.</summary>
    public required IReadOnlyList<string> Components { get; init; }

    /// <summary>The colour to draw them in, such as red.</summary>
    public required Palette Colour { get; init; }
}
