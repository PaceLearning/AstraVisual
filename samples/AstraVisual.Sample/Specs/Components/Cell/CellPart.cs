using System.Text.Json.Serialization;
using AstraVisual.Common;

namespace AstraVisual.Sample;

/// <summary>
/// One of the parts a cell can draw, each in a fixed place with its own textbook tint.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<CellPart>))]
public enum CellPart
{
    /// <summary>The cell's edge, drawn in the cell's colour.</summary>
    Membrane,

    /// <summary>A thicker second line outside the membrane; plant cells only.</summary>
    Wall,

    /// <summary>The fill inside the membrane.</summary>
    Cytoplasm,

    /// <summary>A big violet circle, upper left of centre; not in a bacterium.</summary>
    Nucleus,

    /// <summary>A violet squiggle inside the nucleus, or a loop in a bacterium.</summary>
    Dna,

    /// <summary>A darker dot inside the nucleus.</summary>
    Nucleolus,

    /// <summary>Two orange beans with folds inside; not in a bacterium.</summary>
    Mitochondrion,

    /// <summary>Green ovals with stacked discs; plant cells only.</summary>
    Chloroplast,

    /// <summary>A scatter of small ink dots.</summary>
    Ribosome,

    /// <summary>Teal wavy ribbons beside the nucleus; not in a bacterium.</summary>
    Er,

    /// <summary>A pink stack of curved slabs; not in a bacterium.</summary>
    Golgi,

    /// <summary>A pale blue shape, large in a plant cell and small in an animal cell; not in a bacterium.</summary>
    Vacuole,

    /// <summary>Small red circles; not in a bacterium.</summary>
    Lysosome,

    /// <summary>A wavy tail; bacteria only.</summary>
    Flagellum,
}
