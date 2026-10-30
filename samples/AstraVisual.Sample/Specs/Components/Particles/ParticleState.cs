using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The state of matter a box of particles shows, which says how they are arranged and how they move.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<ParticleState>))]
public enum ParticleState
{
    /// <summary>A lattice that fills the box, each particle jiggling in place.</summary>
    Solid,

    /// <summary>Particles packed in the lower part of the box, drifting past each other under a surface.</summary>
    Liquid,

    /// <summary>Particles spread through the whole box, flying straight and bouncing off the walls.</summary>
    Gas,
}
