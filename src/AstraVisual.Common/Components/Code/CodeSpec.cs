namespace AstraVisual.Common;

/// <summary>
/// A few lines of code in a box with line numbers, and the file's name or language above them.
/// </summary>
public sealed record CodeSpec : ComponentSpec
{
    /// <summary>The size a code box takes when it gives none, in board units.</summary>
    public static readonly Size DefaultSize = new(380, 220);

    /// <summary>The code, with a line break between lines. At most 2000 characters.</summary>
    public required string Code { get; init; }

    /// <summary>The language, such as python, shown above the code. At most 20 characters.</summary>
    public string? Language { get; init; }

    /// <summary>The file's name, such as cache.py, shown above the code instead of the language. At most 40 characters.</summary>
    public string? Title { get; init; }
}
