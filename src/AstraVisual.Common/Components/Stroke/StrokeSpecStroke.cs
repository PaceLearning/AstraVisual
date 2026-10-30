namespace AstraVisual.Common;

/// <summary>
/// Makes the pen mark a freehand stroke through its points, which a person can move.
/// </summary>
public sealed class StrokeSpecStroke : SpecStroke<StrokeSpec>
{
    /// <summary>Marks the mark's points.</summary>
    public StrokeSpecStroke()
    {
        Through(stroke => stroke.Points, (stroke, points) => stroke with { Points = points });
    }
}
