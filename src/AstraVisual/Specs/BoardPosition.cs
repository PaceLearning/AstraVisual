namespace AstraVisual;

/// <summary>
/// Where a board is on its path, as a player shows it: the state playing, its place in the default order, and the two
/// things that hold Next, which the board knows from its path and an app can't work out from the state's name alone.
/// </summary>
/// <param name="Index">The state's place in the default order, counting from 1, or 0 while the whole board shows.</param>
/// <param name="Count">How many states the board stops at.</param>
/// <param name="Title">The state's title, or the board's while the whole board shows.</param>
/// <param name="Notes">The state's notes, for whoever presents it; none while the whole board shows.</param>
/// <param name="Ended">Whether a handler's go of end stopped the board, so Next and clicks do nothing until Back or a jump.</param>
/// <param name="Waiting">Whether the state holds Next until a handler goes somewhere.</param>
public sealed record BoardPosition(int Index, int Count, string? Title, string? Notes, bool Ended, bool Waiting)
{
    /// <summary>Where a board is before it has told its player anything: nothing to show, and only Next to press.</summary>
    public static readonly BoardPosition Start = new(0, 0, null, null, false, false);
}
