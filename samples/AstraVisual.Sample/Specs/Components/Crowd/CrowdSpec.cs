using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A crowd of small things of one kind, such as oxygen molecules, sodium ions or blood cells, drifting gently in a
/// box: a count a state can change makes a gradient visible, and a crowd a state can move makes transport visible. A
/// count of 1 is a single molecule.
/// </summary>
public sealed record CrowdSpec : ComponentSpec
{
    /// <summary>The size a crowd takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(160, 100);

    /// <summary>How many are drawn, from 1 to 40.</summary>
    public required int Count { get; init; }

    /// <summary>What each one looks like; without one, a dot.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public CrowdShape Shape { get; init; }

    /// <summary>The charge written inside an ion, such as + or 2+. At most 3 characters.</summary>
    public string? Charge { get; init; }

    /// <summary>A name under the crowd, such as oxygen. At most 24 characters.</summary>
    public string? Label { get; init; }

    /// <summary>Whether the idle drift is off, so the crowd holds still.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Still { get; init; }
}
