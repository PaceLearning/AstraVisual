namespace AstraVisual.Common;

/// <summary>
/// Where a pointer's arrow tip goes inside a view's SVG, in its viewBox units, and whether the pointer is faint there
/// because it sits just outside the parts.
/// </summary>
/// <param name="X">Across, where the arrow points.</param>
/// <param name="Y">Down, where the arrow points, usually the top of the part.</param>
/// <param name="Faint">Whether the pointer is drawn faint, for one just outside the ends.</param>
public sealed record PointerSpot(double X, double Y, bool Faint = false);
