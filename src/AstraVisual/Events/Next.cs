namespace AstraVisual;

/// <summary>
/// Raised when the reader presses Next, or when a state's hold runs out. With no handler that goes somewhere, the board
/// goes on to the following state. It has no source.
/// </summary>
public sealed record Next : BoardEvent;
