using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// What each small thing in a crowd looks like.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<CrowdShape>))]
public enum CrowdShape
{
    /// <summary>A filled circle, about 14 units across.</summary>
    Dot,

    /// <summary>A circle of about 18 units with the charge written in it.</summary>
    Ion,

    /// <summary>A little cluster of three touching circles of about 10 units each.</summary>
    Molecule,
}
