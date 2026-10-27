using System.Globalization;
using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Where one end of a line, or a step action's view, is fixed: on a component, written in JSON as its id, such as
/// <c>"cache"</c>, on a part of a component, written as its id, a <c>#</c> and the part's name or position counting from
/// 1, such as <c>"cell#nucleus"</c> or <c>"search#4"</c>, or at a place on the board, written as
/// <c>{ "x": 40, "y": 40 }</c>. It is always exactly one of a component or a place.
/// </summary>
[JsonConverter(typeof(AnchorConverter))]
public abstract record Anchor
{
    private Anchor()
    {
    }

    /// <summary>
    /// An end fixed on the component <paramref name="Id"/>, or on its part <paramref name="Part"/> when one is given;
    /// the line stops at that component's outline, and a view goes beside the part when the component's view marks it.
    /// </summary>
    public sealed record OnComponent(string Id, string? Part = null) : Anchor
    {
        /// <summary>
        /// The part's position counting from 1 when <see cref="Part"/> is written as a whole number, such as <c>4</c>,
        /// or null when it is a name or there is no part.
        /// </summary>
        public int? Position => Part is { } part && int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var position) ? position : null;

        /// <summary>How the anchor is written in JSON: the id alone, or the id, a <c>#</c> and the part.</summary>
        public string Written => Part is null ? Id : $"{Id}#{Part}";

        /// <summary>
        /// Reads an anchor written as text: everything before the first <c>#</c> is the component's id and everything
        /// after it the part, so <c>"cell#nucleus"</c> is the part nucleus of the component cell, and <c>"cell"</c> is the
        /// whole component.
        /// </summary>
        public static OnComponent Parse(string written)
        {
            var mark = written.IndexOf('#');

            if (mark < 0)
                return new OnComponent(written);

            return new OnComponent(written[..mark], written[(mark + 1)..]);
        }
    }

    /// <summary>An end fixed at <paramref name="Point"/> on the board.</summary>
    public sealed record AtPoint(Point Point) : Anchor;

    /// <summary>
    /// An end on the component or part written as <paramref name="id"/>, so a spec can be written as <c>From = "app"</c>
    /// or <c>At = "cell#nucleus"</c>.
    /// </summary>
    public static implicit operator Anchor(string id)
    {
        return OnComponent.Parse(id);
    }

    /// <summary>An end at <paramref name="point"/>, so a spec can be written as <c>From = new Point(40, 40)</c>.</summary>
    public static implicit operator Anchor(Point point)
    {
        return new AtPoint(point);
    }
}
