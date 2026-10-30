using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// How much of a DNA ladder is drawn: both strands, or the top one with empty stubs below for the learner to pair.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<DnaShow>))]
public enum DnaShow
{
    /// <summary>Both strands with every base lettered.</summary>
    Both,

    /// <summary>The top strand lettered and the bottom bars as dotted outlines with no letter.</summary>
    Top,
}
