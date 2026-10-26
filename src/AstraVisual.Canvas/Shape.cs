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

/// <summary>
/// The source generated JSON information for what the board sends to the browser, so nothing is found by reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(IReadOnlyList<Shape>))]
internal sealed partial class CanvasJson : JsonSerializerContext;
