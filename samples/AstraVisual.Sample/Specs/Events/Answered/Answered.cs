namespace AstraVisual.Sample;

/// <summary>
/// Raised when the reader answers a question, with the answer they gave.
/// </summary>
/// <param name="Value">The answer, as the button or box showed it.</param>
public sealed record Answered(string Value) : BoardEvent;
