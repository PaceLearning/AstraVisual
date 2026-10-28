namespace AstraVisual;

/// <summary>
/// Raised when a state is entered, once for the state itself and once for each parent entered with it, with the state's
/// id as its source.
/// </summary>
public sealed record Entered : BoardEvent;
