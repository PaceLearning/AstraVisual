namespace AstraVisual.Sample;

/// <summary>
/// One protein set into a membrane: a channel, a pump or a carrier, with a name beside it.
/// </summary>
public sealed record MembraneChannel
{
    /// <summary>What kind of protein: channel, pump or carrier.</summary>
    public required MembraneChannelKind Kind { get; init; }

    /// <summary>The name beside it on the outside face, such as glucose channel. At most 24 characters.</summary>
    public string? Label { get; init; }
}
