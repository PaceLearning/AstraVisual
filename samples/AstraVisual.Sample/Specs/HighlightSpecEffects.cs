namespace AstraVisual.Sample;

/// <summary>
/// The highlight's effects: every component it points at is emphasized while its step plays.
/// </summary>
public sealed class HighlightSpecEffects : StepEffects<HighlightSpec>
{
    /// <summary>Marks the effects the highlight applies.</summary>
    public HighlightSpecEffects()
    {
        Applies(highlight => highlight.Components, highlight => new Emphasize());
    }
}
