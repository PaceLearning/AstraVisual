namespace AstraVisual.Sample;

/// <summary>
/// Turns icons and stickers round and round while the state plays, like something loading.
/// </summary>
public sealed record SpinSpec : StepActionSpec
{
    /// <summary>The ids of the icons or stickers to spin, such as gear.</summary>
    public required IReadOnlyList<string> Components { get; init; }
}
