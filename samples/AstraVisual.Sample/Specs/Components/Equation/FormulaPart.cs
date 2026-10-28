namespace AstraVisual.Sample;

/// <summary>
/// A run of a written formula that is drawn one way: on the line, as a subscript, as a superscript or as a state.
/// </summary>
/// <param name="Kind">How the run is drawn.</param>
/// <param name="Text">The characters in the run.</param>
public sealed record FormulaPart(FormulaPartKind Kind, string Text);
