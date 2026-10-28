using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The source generated JSON information for the programming pieces, so they read without reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(VarsSpec))]
[JsonSerializable(typeof(CallsSpec))]
[JsonSerializable(typeof(ChainSpec))]
[JsonSerializable(typeof(TreeSpec))]
[JsonSerializable(typeof(SetSpec))]
[JsonSerializable(typeof(PointerSpec))]
[JsonSerializable(typeof(FramesSpec))]
[JsonSerializable(typeof(PrintSpec))]
[JsonSerializable(typeof(RevealSpec))]
[JsonSerializable(typeof(TintSpec))]
[JsonSerializable(typeof(BadgeSpec))]
internal sealed partial class ProgrammingJson : JsonSerializerContext;
