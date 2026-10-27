using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>A place on a board, in board units, measured from its top left corner.</summary>
[JsonConverter(typeof(PointConverter))]
public sealed record Point(double X, double Y);
