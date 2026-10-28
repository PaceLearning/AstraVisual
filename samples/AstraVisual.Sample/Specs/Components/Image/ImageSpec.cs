using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// A picture from a web address, with a caption under it.
/// </summary>
public sealed record ImageSpec : ComponentSpec
{
    /// <summary>The size an image takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(240, 180);

    /// <summary>Where the picture is, such as https://example.com/diagram.png.</summary>
    public required string Url { get; init; }

    /// <summary>A short line under the picture. At most 80 characters.</summary>
    public string? Caption { get; init; }

    /// <summary>How the picture fills its box; without one, it fits inside it whole.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public ImageFit Fit { get; init; }
}
