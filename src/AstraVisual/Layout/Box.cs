namespace AstraVisual;

/// <summary>A box on a board, in board units: its top left corner, measured from the board's top left corner, and its size.</summary>
public sealed record Box(double X, double Y, double Width, double Height);
