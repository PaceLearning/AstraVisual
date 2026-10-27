namespace AstraVisual;

/// <summary>
/// Which ends of a line get an arrowhead.
/// </summary>
public enum LineHeads
{
    /// <summary>A head where the line ends, the usual arrow.</summary>
    End,

    /// <summary>A head where the line starts.</summary>
    Start,

    /// <summary>A head at both ends.</summary>
    Both,

    /// <summary>No heads, a plain line.</summary>
    None,
}
