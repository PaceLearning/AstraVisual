using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The ground a population's dots sit on, for camouflage: whether an individual stands out depends on it.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<PopulationGround>))]
public enum PopulationGround
{
    /// <summary>No ground; the dots sit on the board.</summary>
    None,

    /// <summary>Gray brown bark with upright fissures and pale lichen that fades as it darkens.</summary>
    Bark,

    /// <summary>Speckled sand.</summary>
    Sand,

    /// <summary>Grass of short strokes.</summary>
    Grass,

    /// <summary>Water with wavy lines.</summary>
    Water,
}
