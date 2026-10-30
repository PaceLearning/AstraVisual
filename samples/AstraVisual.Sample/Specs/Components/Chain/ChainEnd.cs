using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// What a chain draws after its last node.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<ChainEnd>))]
public enum ChainEnd
{
    /// <summary>A small null tag, for a list that ends.</summary>
    Null,

    /// <summary>Nothing, for a chain that goes on, such as a history.</summary>
    None,
}
