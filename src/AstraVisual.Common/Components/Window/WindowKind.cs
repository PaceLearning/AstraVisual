using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// What a window looks like.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<WindowKind>))]
public enum WindowKind
{
    /// <summary>A browser window with an address bar.</summary>
    Browser,

    /// <summary>A phone with a rounded screen.</summary>
    Phone,

    /// <summary>A dark terminal with a prompt before each line.</summary>
    Terminal,
}
