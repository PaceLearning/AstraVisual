using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// How a picture fills its box.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<ImageFit>))]
public enum ImageFit
{
    /// <summary>The whole picture shows inside the box, with room left over on two sides if it has another shape.</summary>
    Contain,

    /// <summary>The picture fills the box, cut off on two sides if it has another shape.</summary>
    Cover,
}
