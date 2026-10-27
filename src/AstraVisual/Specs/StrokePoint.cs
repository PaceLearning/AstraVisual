namespace AstraVisual;

/// <summary>
/// One point of a freehand stroke, in board units, with how hard a pen pressed there, from 0 to 1. A point drawn with a
/// mouse or finger has no pressure, and the stroke's thickness is worked out from how fast it was drawn instead.
/// </summary>
/// <param name="X">Across the board.</param>
/// <param name="Y">Down the board.</param>
/// <param name="Pressure">How hard a pen pressed, or null when it wasn't drawn with a pen.</param>
public sealed record StrokePoint(double X, double Y, double? Pressure = null);
