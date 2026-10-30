using System.Text.Json.Serialization;

namespace AstraVisual.Common;

/// <summary>
/// What kind of remark a callout makes, which picks its picture and colour.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<CalloutKind>))]
public enum CalloutKind
{
    /// <summary>Something good to know, in blue.</summary>
    Info,

    /// <summary>A handy trick, in green.</summary>
    Tip,

    /// <summary>Something to be careful about, in orange.</summary>
    Warning,

    /// <summary>Something that goes badly wrong, in red.</summary>
    Danger,

    /// <summary>Something to think about, in violet.</summary>
    Question,
}
