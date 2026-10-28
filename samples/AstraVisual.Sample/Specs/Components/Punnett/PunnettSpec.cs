using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A Punnett square with the gametes of one parent along the top and the other down the side, whose cells start empty
/// and fill in with the offspring's genotype as a state picks them.
/// </summary>
public sealed record PunnettSpec : ComponentSpec
{
    /// <summary>The size a punnett takes when it gives none, in board units; 4 by 4 wants 420 by 420.</summary>
    public static readonly Size DefaultSize = new(260, 260);

    /// <summary>The gametes along the top, one parent: 2 or 4 items, each at most 4 characters.</summary>
    public required IReadOnlyList<string> Top { get; init; }

    /// <summary>The gametes down the side, the other parent: as many as the top, each at most 4 characters.</summary>
    public required IReadOnlyList<string> Side { get; init; }

    /// <summary>The parent along the top, such as Father Bb. At most 20 characters.</summary>
    public string? TopLabel { get; init; }

    /// <summary>The parent down the side, such as Mother Bb. At most 20 characters.</summary>
    public string? SideLabel { get; init; }

    /// <summary>Whether every cell shows from the start, for a square used as a reference.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Filled { get; init; }

    /// <summary>The fill of cells with no capital letter, the recessive trait's colour; without one, gray.</summary>
    public Palette? Recessive { get; init; }
}
