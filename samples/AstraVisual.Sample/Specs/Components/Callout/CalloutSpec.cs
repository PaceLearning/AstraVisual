using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A remark in a tinted box with a picture at its left, such as a tip or a warning.
/// </summary>
public sealed record CalloutSpec : ComponentSpec
{
    /// <summary>The size a callout takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(300, 100);

    /// <summary>What kind of remark; without one, info.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public CalloutKind Kind { get; init; }

    /// <summary>What the callout says. At most 200 characters.</summary>
    public required string Text { get; init; }
}
