using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The side of the giving atom that the taking atom is on in a transfer, which sets the way the electrons leave and
/// the way they arrive from.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<TransferSide>))]
public enum TransferSide
{
    /// <summary>The taking atom is to the right.</summary>
    Right,

    /// <summary>The taking atom is to the left.</summary>
    Left,

    /// <summary>The taking atom is above.</summary>
    Above,

    /// <summary>The taking atom is below.</summary>
    Below,
}
