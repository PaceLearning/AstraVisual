namespace AstraVisual;

/// <summary>
/// Raised when an action finishes, with the action's id as its source: when an effect that plays once ends or one that
/// arrives somewhere arrives, as soon as a lasting effect or a view is on, or when a question is answered.
/// </summary>
public sealed record Done : BoardEvent;
