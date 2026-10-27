namespace AstraVisual;

/// <summary>How a component is drawn on a board.</summary>
public enum PlacedKind
{
    /// <summary>A box at a place and size, drawn by its view.</summary>
    Box,
    /// <summary>A line between two anchors.</summary>
    Line,
    /// <summary>A freehand stroke through points.</summary>
    Stroke,
}
