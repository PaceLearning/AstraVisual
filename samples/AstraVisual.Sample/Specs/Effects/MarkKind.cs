using System.Text.Json.Serialization;

namespace AstraVisual.Sample;

/// <summary>
/// The badges a state can pin on a component's corner.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<MarkKind>))]
public enum MarkKind
{
    /// <summary>A green tick, for something right or done.</summary>
    Check,

    /// <summary>A red cross, for something wrong.</summary>
    Cross,

    /// <summary>A blue question mark, for something to think about.</summary>
    Question,

    /// <summary>A yellow star, for something special.</summary>
    Star,

    /// <summary>An orange warning sign.</summary>
    Warning,
}
