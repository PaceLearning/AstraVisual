using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>
/// Which side of a component a step action's view goes on. Each is written in JSON as its name in lowercase, such as
/// <c>"left"</c>.
/// </summary>
[JsonConverter(typeof(SideConverter))]
public enum Side
{
    /// <summary>To the right, lined up with the component's top.</summary>
    Right,

    /// <summary>To the left, lined up with the component's top.</summary>
    Left,

    /// <summary>Above, lined up with the component's left edge.</summary>
    Above,

    /// <summary>Below, lined up with the component's left edge.</summary>
    Below,

    /// <summary>
    /// Whichever of the four sides leaves the most free room around the component once the view is in, worked out by
    /// <see cref="BoardGeometry.FindSide"/> from where everything else on the board sits.
    /// </summary>
    Auto,
}
