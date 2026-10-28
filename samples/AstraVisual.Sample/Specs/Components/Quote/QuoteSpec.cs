namespace AstraVisual.Sample;

/// <summary>
/// Someone's words, set off with a big quotation mark and who said them.
/// </summary>
public sealed record QuoteSpec : ComponentSpec
{
    /// <summary>The size a quote takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(320, 140);

    /// <summary>The words quoted. At most 240 characters.</summary>
    public required string Text { get; init; }

    /// <summary>Who said them, such as Phil Karlton. At most 60 characters.</summary>
    public string? Author { get; init; }
}
