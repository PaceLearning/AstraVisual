namespace AstraVisual.Common;

/// <summary>
/// Which answers a handler listens for.
/// </summary>
public sealed record AnsweredMatch : IEventMatch<Answered>
{
    /// <summary>Only this answer, or null for any.</summary>
    public string? Is { get; init; }

    /// <summary>Any answer but this one, or null to leave none out.</summary>
    public string? IsNot { get; init; }

    /// <inheritdoc />
    public bool Fits(Answered answered) =>
        (Is is null || Is == answered.Value) && (IsNot is null || IsNot != answered.Value);
}
