using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says that a component is a line between two anchors instead of a box, the way <see cref="SpecReferences{TSpec}"/>
/// says which fields hold component ids. The board draws the line and stops it at the outline of any component it is
/// anchored on, and checking makes sure those components are on the board.
/// </summary>
/// <typeparam name="TSpec">The component that is a line.</typeparam>
public abstract class SpecLine<TSpec>
{
    private Func<TSpec, Line?> _find = _ => null;
    private Func<TSpec, Anchor, Anchor, Point?, TSpec>? _reanchor;
    private Func<TSpec, Point?> _via = _ => null;
    private LineHeads _heads = LineHeads.End;

    /// <summary>
    /// Marks the fields that hold where the line starts and where it ends. With <paramref name="reanchor"/>, which copies
    /// the component with new ends and bend, such as
    /// <c>(arrow, from, to, via) =&gt; arrow with { From = from, To = to, Via = via }</c>, a person can drag the line's ends,
    /// bend it, or move the whole line; without it, the line can't be changed on the board.
    /// </summary>
    protected void Between(Expression<Func<TSpec, Anchor?>> from, Expression<Func<TSpec, Anchor?>> to, Func<TSpec, Anchor, Anchor, Point?, TSpec>? reanchor = null)
    {
        if (from.Body is not MemberExpression fromMember || to.Body is not MemberExpression toMember)
            throw new ArgumentException("A line's ends need to be properties of the component, such as arrow => arrow.From and arrow => arrow.To.");

        var fromName = JsonPaths.Validation("", fromMember.Member.Name);
        var toName = JsonPaths.Validation("", toMember.Member.Name);
        var getFrom = from.Compile();
        var getTo = to.Compile();

        _find = spec => getFrom(spec) is { } start && getTo(spec) is { } end ? new Line(start, fromName, end, toName, _heads, _via(spec)) : null;
        _reanchor = reanchor;
    }

    /// <summary>
    /// Marks the field that holds the point the line bends through, if any, such as an arrow's <c>via</c>; without it, the
    /// line is always straight.
    /// </summary>
    protected void Bend(Expression<Func<TSpec, Point?>> via)
    {
        if (via.Body is not MemberExpression)
            throw new ArgumentException("A line's bend needs to be a property of the component, such as arrow => arrow.Via.", nameof(via));

        _via = via.Compile();
    }

    /// <summary>Sets which ends get an arrowhead; without this, the end does.</summary>
    protected void Heads(LineHeads heads)
    {
        _heads = heads;
    }

    /// <summary>The line <paramref name="spec"/> draws, or null when one of its ends is missing.</summary>
    public Line? Find(TSpec spec)
    {
        return _find(spec);
    }

    /// <summary>Whether a person can move the line's ends on the board.</summary>
    public bool CanReanchor => _reanchor is not null;

    /// <summary>
    /// A copy of <paramref name="spec"/> going from <paramref name="from"/> to <paramref name="to"/>, bending through
    /// <paramref name="via"/> or straight when it is null, or null when the line can't be changed.
    /// </summary>
    public TSpec? Reanchor(TSpec spec, Anchor from, Anchor to, Point? via)
    {
        return _reanchor is null ? default : _reanchor(spec, from, to, via);
    }
}

/// <summary>
/// A line between two anchors, with the path of each end inside its component, such as <c>from</c>.
/// </summary>
/// <param name="From">Where the line starts.</param>
/// <param name="FromPath">The path of the start inside the component.</param>
/// <param name="To">Where the line ends.</param>
/// <param name="ToPath">The path of the end inside the component.</param>
/// <param name="Heads">Which ends get an arrowhead.</param>
/// <param name="Via">The point the line bends through, or null for a straight line.</param>
public sealed record Line(Anchor From, string FromPath, Anchor To, string ToPath, LineHeads Heads, Point? Via = null);
