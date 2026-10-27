namespace AstraVisual.Mcp;

/// <summary>
/// Where an app keeps its boards, so the MCP tools can read and save them by id. The library leaves where boards live to
/// the app: a database, files, or a board shown live on screen.
/// </summary>
public interface IBoardStore
{
    /// <summary>Every board the AI may work on, with its id and title.</summary>
    Task<IReadOnlyList<BoardEntry>> ListAsync(CancellationToken cancellation);

    /// <summary>The board kept as <paramref name="id"/>, or null when there is none.</summary>
    Task<BoardSpec?> GetAsync(string id, CancellationToken cancellation);

    /// <summary>
    /// Keeps <paramref name="board"/> as <paramref name="id"/>, which has already passed every check, or gives back false
    /// when the store won't keep a board under that id.
    /// </summary>
    Task<bool> SaveAsync(string id, BoardSpec board, CancellationToken cancellation);

    /// <summary>Deletes the board kept as <paramref name="id"/>, or gives back false when there is none or the store won't delete it.</summary>
    Task<bool> DeleteAsync(string id, CancellationToken cancellation);
}

/// <summary>One board in an <see cref="IBoardStore"/>, as the AI sees it in the list.</summary>
/// <param name="Id">The id the tools read and save the board by.</param>
/// <param name="Title">The board's title, or null when it has none.</param>
public sealed record BoardEntry(string Id, string? Title);
