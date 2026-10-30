using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// What kind of protein is set into a membrane, which picks its colour.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<MembraneChannelKind>))]
public enum MembraneChannelKind
{
    /// <summary>A channel protein, in teal: a door that lets one kind of thing diffuse through.</summary>
    Channel,

    /// <summary>A pump, in violet with an ATP tag at its inner end: moves things against their gradient.</summary>
    Pump,

    /// <summary>A carrier protein, in blue: binds a thing and passes it across.</summary>
    Carrier,
}
