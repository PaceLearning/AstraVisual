using System.Linq.Expressions;

namespace AstraVisual;

/// <summary>
/// Says where a step action's view goes: beside a component, on one side of it, or at a place on the board. Checking
/// makes sure a component it is anchored on is on the board.
/// </summary>
/// <typeparam name="TSpec">The step action whose view is placed.</typeparam>
public abstract class SpecPlace<TSpec>
{
    private Func<TSpec, Place?> _find = _ => null;

    /// <summary>
    /// The side of a component the view goes on unless the action's own <c>"side"</c> says otherwise, or null until
    /// <see cref="Near"/> marks the anchor.
    /// </summary>
    public Side? DefaultSide { get; private set; }

    /// <summary>Marks the field that holds where the view is anchored, and which side of a component it goes on.</summary>
    protected void Near(Expression<Func<TSpec, Anchor?>> at, Side side)
    {
        if (at.Body is not MemberExpression member)
            throw new ArgumentException("A view's anchor needs to be a property of the step action, such as popup => popup.At.", nameof(at));

        var name = JsonPaths.Validation("", member.Member.Name);
        var get = at.Compile();

        DefaultSide = side;

        _find = spec => get(spec) is { } anchor ? new Place(anchor, name, side) : null;
    }

    /// <summary>Where <paramref name="spec"/>'s view goes, or null when its anchor is missing.</summary>
    public Place? Find(TSpec spec)
    {
        return _find(spec);
    }
}

/// <summary>Where a step action's view goes, with the path of its anchor inside the action, such as <c>at</c>.</summary>
/// <param name="At">What the view is anchored on: a component, or a place on the board.</param>
/// <param name="AtPath">The path of the anchor inside the step action.</param>
/// <param name="Side">Which side of a component the view goes on; a view at a place sits with its corner on it.</param>
public sealed record Place(Anchor At, string AtPath, Side Side);
