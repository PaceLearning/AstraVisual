using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The source generated JSON information for the sample's own specs, so they read without reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(CardSpec))]
[JsonSerializable(typeof(HighlightSpec))]
[JsonSerializable(typeof(ArrowSpec))]
[JsonSerializable(typeof(PopupSpec))]
[JsonSerializable(typeof(StrokeSpec))]
[JsonSerializable(typeof(NoteSpec))]
internal sealed partial class SampleJson : JsonSerializerContext;
