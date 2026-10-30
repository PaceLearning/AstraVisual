namespace AstraVisual.Common;

/// <summary>
/// Slides a component from where it sits to another place while its state plays, through bends if it has any, once or
/// over and over. Only the view moves; the outline the board draws and the lines anchored on the component stay put,
/// so it suits components without an outline.
/// </summary>
/// <param name="To">Where the component's top left corner ends up.</param>
/// <param name="Via">The points the path bends through on the way, in order.</param>
/// <param name="Seconds">How long one trip takes.</param>
/// <param name="Repeat">Whether the trip plays again and again while the state plays.</param>
public sealed record MoveTo(Point To, IReadOnlyList<Point> Via, double Seconds, bool Repeat) : Effect;
