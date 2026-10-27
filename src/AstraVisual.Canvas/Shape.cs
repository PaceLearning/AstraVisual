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
internal sealed record Shape(string Id, double X, double Y, double Width, double Height, Outline Outline);

/// <summary>A rectangle on the board, in board units.</summary>
internal sealed record Area(double X, double Y, double Width, double Height);

/// <summary>
/// What the current step looks like on the canvas, sent to the browser as JSON.
/// </summary>
/// <param name="Area">The area around the step's camera components, or null to show the whole board.</param>
/// <param name="Focus">The ids of the components in focus, or null when every component is.</param>
/// <param name="Emphasized">The ids of the components the step emphasizes, whose outlines stand out.</param>
internal sealed record StepView(Area? Area, IReadOnlyList<string>? Focus, IReadOnlyList<string> Emphasized);

/// <summary>
/// The source generated JSON information for what the board sends to the browser, so nothing is found by reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(IReadOnlyList<Shape>))]
[JsonSerializable(typeof(StepView))]
internal sealed partial class CanvasJson : JsonSerializerContext;
