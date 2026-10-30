namespace AstraVisual.Common;

/// <summary>
/// The highlight's references: every id in its components has to be on the board.
/// </summary>
public sealed class HighlightSpecReferences : SpecReferences<HighlightSpec>
{
    /// <summary>Marks the fields that hold component ids.</summary>
    public HighlightSpecReferences()
    {
        IdsIn(highlight => highlight.Components, (highlight, ids) => highlight with { Components = ids });
    }
}
