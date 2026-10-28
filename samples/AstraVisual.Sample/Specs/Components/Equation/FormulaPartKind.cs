namespace AstraVisual.Sample;

/// <summary>
/// What a part of a written formula is, which says how a view draws it.
/// </summary>
public enum FormulaPartKind
{
    /// <summary>Symbols and brackets, written on the line.</summary>
    Text,

    /// <summary>A count after a symbol or a bracket group, written as a subscript.</summary>
    Subscript,

    /// <summary>The charge, written as a superscript.</summary>
    Charge,

    /// <summary>The state, such as aq, written small and muted in brackets.</summary>
    State,
}
