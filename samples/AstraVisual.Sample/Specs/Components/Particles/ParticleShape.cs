using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// What each particle in a box of particles looks like.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<ParticleShape>))]
public enum ParticleShape
{
    /// <summary>A single filled circle, an atom or a particle in general.</summary>
    Dot,

    /// <summary>A small cluster of three touching circles, a molecule that stays whole.</summary>
    Molecule,
}
