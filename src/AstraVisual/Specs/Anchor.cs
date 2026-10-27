using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Where one end of a line is fixed: on a component, written in JSON as its id, such as <c>"cache"</c>, or at a place
/// on the board, written as <c>{ "x": 40, "y": 40 }</c>. It is always exactly one of the two.
/// </summary>
[JsonConverter(typeof(AnchorConverter))]
public abstract record Anchor
{
    private Anchor()
    {
    }

    /// <summary>An end fixed on the component <paramref name="Id"/>; the line stops at that component's outline.</summary>
    public sealed record OnComponent(string Id) : Anchor;

    /// <summary>An end fixed at <paramref name="Point"/> on the board.</summary>
    public sealed record AtPoint(Point Point) : Anchor;

    /// <summary>An end on the component <paramref name="id"/>, so a spec can be written as <c>From = "app"</c>.</summary>
    public static implicit operator Anchor(string id)
    {
        return new OnComponent(id);
    }

    /// <summary>An end at <paramref name="point"/>, so a spec can be written as <c>From = new Point(40, 40)</c>.</summary>
    public static implicit operator Anchor(Point point)
    {
        return new AtPoint(point);
    }
}
