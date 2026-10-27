using System.Text.Json.Serialization;

namespace AstraVisual;

/// <summary>How big something is, in board units.</summary>
[JsonConverter(typeof(SizeConverter))]
public sealed record Size(double Width, double Height);
