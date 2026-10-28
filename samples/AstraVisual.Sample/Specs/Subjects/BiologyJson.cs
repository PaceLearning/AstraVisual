using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The source generated JSON information for the biology specs, so they read without reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(CellSpec))]
[JsonSerializable(typeof(CrowdSpec))]
[JsonSerializable(typeof(MembraneSpec))]
[JsonSerializable(typeof(DnaSpec))]
[JsonSerializable(typeof(PunnettSpec))]
[JsonSerializable(typeof(PopulationSpec))]
[JsonSerializable(typeof(UnzipSpec))]
[JsonSerializable(typeof(ShiftSpec))]
[JsonSerializable(typeof(TrendSpec))]
[JsonSerializable(typeof(CullSpec))]
[JsonSerializable(typeof(ToneSpec))]
internal sealed partial class BiologyJson : JsonSerializerContext;
