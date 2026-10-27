namespace AstraVisual;

/// <summary>
/// Which way something travels along a line under <see cref="Flowing"/>.
/// </summary>
public enum FlowDirection
{
    /// <summary>From the line's start to its end, the way its arrow usually points.</summary>
    Forward,

    /// <summary>From the line's end back to its start.</summary>
    Back,
}
