namespace AstraVisual.Sample;

/// <summary>
/// One atom of a dot and cross diagram: its element, where its outer shell circle sits, how many outer electrons it
/// brings, and whether they are drawn as crosses.
/// </summary>
public sealed record DotcrossAtom
{
    /// <summary>The element symbol, such as C or Cl: a capital letter with an optional lowercase one.</summary>
    public required string Element { get; init; }

    /// <summary>How far across the drawing the circle's centre sits, from 0 to 100.</summary>
    public required double X { get; init; }

    /// <summary>How far down the drawing the circle's centre sits, from 0 to 100.</summary>
    public required double Y { get; init; }

    /// <summary>How many outer electrons the atom brings, from 0 to 8.</summary>
    public required int Outer { get; init; }

    /// <summary>Whether the atom's electrons are drawn as crosses; without one, as dots.</summary>
    public bool Cross { get; init; }
}
