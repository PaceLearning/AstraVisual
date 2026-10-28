using System.Text.Json.Serialization;

namespace AstraVisual.Canvas;

/// <summary>
/// One outline the board's canvas paints, in board units, sent to the browser as JSON.
/// </summary>
/// <param name="Id">The component's id, which seeds the wobble so the outline looks the same on every paint.</param>
/// <param name="X">The left edge of the component's box.</param>
/// <param name="Y">The top edge of the component's box.</param>
/// <param name="Width">How wide the component's box is.</param>
/// <param name="Height">How tall the component's box is.</param>
/// <param name="Outline">The shape to sketch.</param>
/// <param name="Colour">The palette name to sketch it in, such as red, or null for the board's ink.</param>
/// <param name="Path">For a Path outline, the SVG path to sketch, in a square 100 units wide and tall that the canvas
/// stretches to the box; null for any other outline.</param>
internal sealed record Shape(string Id, double X, double Y, double Width, double Height, Outline Outline, string? Colour, string? Path = null);

/// <summary>A rectangle on the board, in board units.</summary>
internal sealed record Area(double X, double Y, double Width, double Height);

/// <summary>
/// What the current state looks like on the canvas, sent to the browser as JSON.
/// </summary>
/// <param name="Area">The area around the state's camera components, rectangles and action views, or null when there is
/// none, so the canvas shows the whole board unless it has parts to frame.</param>
/// <param name="Focus">The ids of the components in focus, or null when every component is.</param>
/// <param name="Emphasized">The ids of the components the state emphasizes, whose outlines stand out.</param>
/// <param name="Moved">The ids of the components a MoveTo effect moves, which the canvas slides from where they were
/// drawn before to their new place, and back when the effect ends.</param>
/// <param name="State">The name of the state shown, or null for none, so the canvas knows when the state changes and
/// drops a person's own pan and zoom.</param>
/// <param name="Parts">The parts of components the camera frames as well as Area, which the canvas measures in the
/// component's view.</param>
internal sealed record StepView(Area? Area, IReadOnlyList<string>? Focus, IReadOnlyList<string> Emphasized, IReadOnlyList<string> Moved, string? State, IReadOnlyList<CameraPart> Parts);

/// <summary>A part of a component a state's camera frames.</summary>
/// <param name="Id">The component's id.</param>
/// <param name="Parts">The data-part values that mark the part in the component's view: its position and its name, as
/// far as they are known.</param>
/// <param name="Fallback">The component's whole box, framed instead when its view marks no such part.</param>
internal sealed record CameraPart(string Id, IReadOnlyList<string> Parts, Area Fallback);

/// <summary>
/// One end of a line the canvas paints: the point it heads from, and for an end on a component, that component's box
/// and outline, where the line is cut.
/// </summary>
/// <param name="X">The end's point across, the middle of the component for an end on one.</param>
/// <param name="Y">The end's point down.</param>
/// <param name="Box">The box of the component the end is on, or null for an end at a place.</param>
/// <param name="Outline">The outline of the component the end is on, or null for an end at a place.</param>
/// <param name="Id">The id of the component the end is on, so the end follows it while it is dragged.</param>
/// <param name="Parts">For an end on a part, the data-part values that mark the part in the component's view, so the
/// canvas ends the line at the part's box instead; null for an end on a whole component or a place.</param>
/// <param name="Path">For an end on a component with a Path outline, its SVG path in the square of 100 units, so the
/// canvas cuts the line where it crosses the path; null otherwise.</param>
internal sealed record LineEnd(double X, double Y, Area? Box, Outline? Outline, string? Id, IReadOnlyList<string>? Parts = null, string? Path = null);

/// <summary>One line the canvas paints, between two ends, sent to the browser as JSON.</summary>
/// <param name="Id">The line component's id, which seeds the wobble.</param>
/// <param name="From">Where the line starts.</param>
/// <param name="To">Where the line ends.</param>
/// <param name="Heads">Which ends get an arrowhead.</param>
/// <param name="Faded">Whether the camera is elsewhere, so the line fades back.</param>
/// <param name="Editable">Whether a person can drag the line's ends or the whole line.</param>
/// <param name="Via">The point the line bends through, or null for a straight line.</param>
/// <param name="Colour">The palette name to draw the line and its heads in, or null for the board's ink.</param>
/// <param name="Curve">The points the line curves through, in order, which win over Via, or null when it has none.</param>
/// <param name="Dashed">Whether the line is drawn dashed, by its own field or a Dashed effect.</param>
/// <param name="Flow">How dots travel along the line under a Flowing effect, or null when nothing flows.</param>
/// <param name="Retargeted">Whether a Retarget effect gives the line its end, so the canvas slides the end when it
/// changes, and when the effect ends.</param>
internal sealed record LineShape(string Id, LineEnd From, LineEnd To, LineHeads Heads, bool Faded, bool Editable, Point? Via, string? Colour, IReadOnlyList<Point>? Curve, bool Dashed, LineFlow? Flow, bool Retargeted);

/// <summary>How dots travel along a line under a Flowing effect.</summary>
/// <param name="Forward">Whether they travel from the line's start to its end, rather than back.</param>
/// <param name="Speed">How fast they travel, in board units per second.</param>
internal sealed record LineFlow(bool Forward, double Speed);

/// <summary>One freehand stroke the canvas paints, sent to the browser as JSON.</summary>
/// <param name="Id">The stroke component's id.</param>
/// <param name="Points">The points it passes through, with a pen's pressure where it was drawn with one.</param>
/// <param name="Faded">Whether the camera is elsewhere, so the stroke fades back.</param>
/// <param name="Colour">The palette name to fill the stroke with, or null for the board's ink.</param>
internal sealed record StrokeShape(string Id, IReadOnlyList<StrokePoint> Points, bool Faded, string? Colour);

/// <summary>What the create tool makes, so the canvas can draw the box being dragged out in its outline.</summary>
/// <param name="Outline">The outline of the component the tool creates.</param>
/// <param name="Width">Its default width, used when a person clicks instead of dragging.</param>
/// <param name="Height">Its default height.</param>
/// <param name="Path">For a Path outline, the SVG path of what the tool creates, in the square of 100 units.</param>
internal sealed record CreateShape(Outline Outline, double Width, double Height, string? Path = null);

/// <summary>
/// The source generated JSON information for what the board sends to the browser, so nothing is found by reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(IReadOnlyList<Shape>))]
[JsonSerializable(typeof(IReadOnlyList<LineShape>))]
[JsonSerializable(typeof(IReadOnlyList<StrokeShape>))]
[JsonSerializable(typeof(StepView))]
[JsonSerializable(typeof(CreateShape))]
[JsonSerializable(typeof(IReadOnlyList<string>))]
internal sealed partial class CanvasJson : JsonSerializerContext;
