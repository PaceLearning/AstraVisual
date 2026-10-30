using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// The state of mitosis a cell's chromosomes are drawn in, for a filmstrip of cells one per phase.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<CellPhase>))]
public enum CellPhase
{
    /// <summary>A tangle of chromatin inside the nucleus.</summary>
    Interphase,

    /// <summary>Four X shaped chromosomes condensed inside the cell.</summary>
    Prophase,

    /// <summary>The X shapes lined up across the middle of the cell.</summary>
    Metaphase,

    /// <summary>The halves pulled apart to the two ends of the cell.</summary>
    Anaphase,

    /// <summary>Two new nuclei and a pinch in the membrane.</summary>
    Telophase,
}
