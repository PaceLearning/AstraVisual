using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says that a component is a freehand stroke through a list of points instead of a box, the way
/// <see cref="SpecLine{TSpec}"/> says a component is a line. The board draws the stroke in ink with a hand drawn
/// thickness, and a person can select and move it.
/// </summary>
/// <typeparam name="TSpec">The component that is a stroke.</typeparam>
public abstract class SpecStroke<TSpec>
{
    private Func<TSpec, IReadOnlyList<StrokePoint>?> _points = _ => null;
    private Func<TSpec, IReadOnlyList<StrokePoint>, TSpec>? _repoint;

    /// <summary>
    /// Marks the field that holds the stroke's points. With <paramref name="repoint"/>, which copies the component with
    /// new points, such as <c>(stroke, points) =&gt; stroke with { Points = points }</c>, a person can move the stroke;
    /// without it, the stroke can't be moved on the board.
    /// </summary>
    protected void Through(Expression<Func<TSpec, IReadOnlyList<StrokePoint>?>> points, Func<TSpec, IReadOnlyList<StrokePoint>, TSpec>? repoint = null)
    {
        if (points.Body is not MemberExpression)
            throw new ArgumentException("A stroke's points need to be a property of the component, such as stroke => stroke.Points.", nameof(points));

        _points = points.Compile();
        _repoint = repoint;
    }

    /// <summary>The points <paramref name="spec"/> passes through, or null when it has none.</summary>
    public IReadOnlyList<StrokePoint>? Find(TSpec spec)
    {
        return _points(spec);
    }

    /// <summary>Whether a person can move the stroke on the board.</summary>
    public bool CanRepoint => _repoint is not null;

    /// <summary>A copy of <paramref name="spec"/> through <paramref name="points"/>, or null when the stroke can't be moved.</summary>
    public TSpec? Repoint(TSpec spec, IReadOnlyList<StrokePoint> points)
    {
        return _repoint is null ? default : _repoint(spec, points);
    }
}
