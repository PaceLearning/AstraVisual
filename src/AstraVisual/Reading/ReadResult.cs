namespace AstraVisual;

/// <summary>
/// What reading gave back: either the spec, when nothing was wrong, or every problem at its path, never both.
/// </summary>
/// <typeparam name="TSpec">The spec that was read.</typeparam>
public abstract record ReadResult<TSpec>
{
    private ReadResult()
    {
    }

    /// <summary>The spec was read, with nothing wrong.</summary>
    /// <param name="Spec">The spec that was read.</param>
    public sealed record Read(TSpec Spec) : ReadResult<TSpec>;

    /// <summary>The spec could not be read.</summary>
    /// <param name="Problems">Everything that was wrong, each at its path.</param>
    public sealed record Failed(IReadOnlyList<Problem> Problems) : ReadResult<TSpec>;

    /// <summary>Reading failed with one problem, <paramref name="message"/> at <paramref name="path"/>.</summary>
    public static ReadResult<TSpec> Fail(string path, string message)
    {
        return new Failed([new Problem(path, message)]);
    }

    /// <summary>Reading failed with every one of <paramref name="problems"/>.</summary>
    public static ReadResult<TSpec> Fail(IReadOnlyList<Problem> problems)
    {
        return new Failed(problems);
    }

    /// <summary>Lets a reader return the spec it read as it is.</summary>
    public static implicit operator ReadResult<TSpec>(TSpec spec)
    {
        return new Read(spec);
    }
}
