using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// How a bond between two atoms is drawn, which on paper says whether it lies flat, comes forward or goes back.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<BondStyle>))]
public enum BondStyle
{
    /// <summary>A stick in the plane of the page.</summary>
    Plain,

    /// <summary>A filled wedge widening toward the second atom, for a bond coming out of the page.</summary>
    Wedge,

    /// <summary>A run of short strokes widening toward the second atom, for a bond going into the page.</summary>
    Dash,
}
