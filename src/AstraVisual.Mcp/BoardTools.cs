using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace AstraVisual.Mcp;

/// <summary>
/// The MCP tools that let an AI work on an app's boards: read the guide written from each piece's descriptor, list the
/// boards, read one, check a board, and save it once it passes every check. The app hosts them however it likes and says
/// where boards live with an <see cref="IBoardStore"/>.
/// </summary>
/// <remarks>
/// Builds the tools over the boards in <paramref name="store"/>, describing them with <paramref name="guide"/>, checking
/// them with <paramref name="checker"/> and writing them with <paramref name="writer"/>.
/// </remarks>
[McpServerToolType]
public sealed class BoardTools(IBoardStore store, BoardGuide guide, BoardChecker checker, BoardWriter writer)
{
    // How to use the tools together, after the guide.
    private const string Work = """
        ## Working on a board

        Use list_boards to find the board, get_board to see what is on it, change the JSON, check_board until it has no
        problems, then set_board. Keep the ids of things you don't mean to change, so lines and steps that point at them
        still work.
        """;

    private readonly IBoardStore _store = store;
    private readonly BoardGuide _guide = guide;
    private readonly BoardChecker _checker = checker;
    private readonly BoardWriter _writer = writer;

    /// <summary>How to write a board with the app's pieces.</summary>
    [McpServerTool(Name = "get_guide", ReadOnly = true), Description("How to write an AstraVisual board with this app's pieces: the board's format, every component and step action it knows, what their fields mean, and an example of each. Read this before writing a board.")]
    public string GetGuide()
    {
        return $"{_guide.Write()}\n{Work}";
    }

    /// <summary>The boards the AI may work on.</summary>
    [McpServerTool(Name = "list_boards", ReadOnly = true), Description("Lists the boards you can work on, each with its id and title.")]
    public async Task<string> ListBoards(CancellationToken cancellation)
    {
        var boards = await _store.ListAsync(cancellation);

        if (boards.Count == 0)
            return "There are no boards yet.";

        return string.Join("\n", boards.Select(board => board.Title is null ? board.Id : $"{board.Id}: {board.Title}"));
    }

    /// <summary>One board as JSON.</summary>
    [McpServerTool(Name = "get_board", ReadOnly = true), Description("Gives back a board as JSON, the way set_board takes it.")]
    public async Task<string> GetBoard([Description("The board's id, from list_boards.")] string id, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        return _writer.Write(board);
    }

    /// <summary>What is wrong with a board, without saving it.</summary>
    [McpServerTool(Name = "check_board", ReadOnly = true), Description("Checks a board without saving it, and lists every problem at its path, written as a fix.")]
    public string CheckBoard([Description("The whole board, as a JSON object.")] JsonElement board)
    {
        if (_checker.Check(board) is ReadResult<BoardSpec>.Failed failed)
            return string.Join("\n", failed.Problems.Select(problem => $"{problem.Path}: {problem.Message}"));

        return "The board has no problems.";
    }

    /// <summary>Saves a board once it passes every check.</summary>
    [McpServerTool(Name = "set_board"), Description("Saves a board under an id, replacing what was there. The board is checked first; if anything is wrong, nothing is saved and the problems come back at their paths.")]
    public async Task<string> SetBoard([Description("The board's id, from list_boards.")] string id, [Description("The whole board, as a JSON object.")] JsonElement board, CancellationToken cancellation)
    {
        var result = _checker.Check(board);

        if (result is ReadResult<BoardSpec>.Failed failed)
            return "Nothing was saved. Fix these and try again:\n" + string.Join("\n", failed.Problems.Select(problem => $"{problem.Path}: {problem.Message}"));

        if (result is not ReadResult<BoardSpec>.Read { Spec: var read })
            return "Nothing was saved.";

        if (!await _store.SaveAsync(id, read, cancellation))
            return $"Nothing was saved: board '{id}' can't be kept here. Use list_boards to find the ids.";

        return $"Saved board '{id}' with {read.Components.Count} components and {read.Steps?.Count ?? 0} steps.";
    }
}
