using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The source generated JSON information for the chemistry specs, so they read without reflection.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(EquationSpec))]
[JsonSerializable(typeof(MoleculeSpec))]
[JsonSerializable(typeof(AtomSpec))]
[JsonSerializable(typeof(ParticlesSpec))]
[JsonSerializable(typeof(ProfileSpec))]
[JsonSerializable(typeof(BalanceSpec))]
[JsonSerializable(typeof(HeatSpec))]
[JsonSerializable(typeof(CatalyseSpec))]
[JsonSerializable(typeof(DotcrossSpec))]
[JsonSerializable(typeof(LatticeSpec))]
[JsonSerializable(typeof(JoinSpec))]
[JsonSerializable(typeof(TransferSpec))]
internal sealed partial class ChemistryJson : JsonSerializerContext;
