using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace AstraVisual.Sample;

/// <summary>
/// The sample's MCP tools, which let an AI read and change the live board every open app page shows. Only a demo: the
/// library's own MCP server will describe each app's pieces from their registrations instead of a written guide.
/// </summary>
/// <remarks>Builds the tools over <paramref name="live"/>, checking boards with <paramref name="checker"/> and writing them with <paramref name="writer"/>.</remarks>
[McpServerToolType]
public sealed class BoardTools(LiveBoard live, BoardChecker checker, BoardWriter writer)
{
    private const string Guide = """
        AstraVisual board, as drawn in the sample app. A board is JSON:
        { "title": "...", "canvas": { "width": 1300, "height": 560 }, "components": [ ... ], "steps": [ ... ] }

        Positions and sizes are in board units, with x across and y down from the top left of the canvas. Every component
        has a unique "id", and may have "at": { "x", "y" } (its top left corner), "size": { "width", "height" } and
        "colour", one of: ink, gray, red, orange, yellow, green, teal, blue, violet, pink (ink when left out).

        Components, named by "type":
        - card: a box for one thing. "label" (at most 30 characters), "detail" (a short second line, at most 60). Default
          size 200 by 110. Without "at" the board lays cards out in a row.
        - arrow: a line between two things. "from" and "to" are each a component id, such as "cache", or a place
          { "x", "y" }. "label" (optional, sits on the middle), "via" (optional place the arrow bends through). An arrow
          has no "at" or "size".
        - note: a sticky note. "text" (at most 200 characters, may have line breaks). Default size 160 by 160, filled
          yellow unless it has a colour. A person can close a note down to a tab: it then has "closed": true, "size"
          150 by 40, and "openSize", the size it opens back to.
        - stroke: a freehand pen mark. "points": [ { "x", "y", "pressure" (optional, 0 to 1) }, ... ].

        Steps play one after another like slides. Each step may have "title", "notes" (for the presenter only), "camera"
        (the component ids the step frames; without one, the whole board) and "actions", each named by "do":
        - highlight: "components", a list of component ids to emphasize while the step plays.
        - popup: "at", a component id the popup shows beside (or a place), and "text" (at most 120 characters).

        Work like this: get_board to see what is there, change the JSON, check_board until it has no problems, then
        set_board. Keep the ids of things you don't mean to change, so arrows and steps that point at them still work.
        Everyone with the app open sees the change at once, and can undo it with Ctrl+Z.
        """;

    private readonly LiveBoard _live = live;
    private readonly BoardChecker _checker = checker;
    private readonly BoardWriter _writer = writer;

    /// <summary>How to write a board for the sample app.</summary>
    [McpServerTool(Name = "get_guide", ReadOnly = true), Description("How to write a board for the AstraVisual sample app: the components, colours, steps and step actions it knows. Read this before writing a board.")]
    public static string GetGuide()
    {
        return Guide;
    }

    /// <summary>The live board as JSON, with the step playing.</summary>
    [McpServerTool(Name = "get_board", ReadOnly = true), Description("The board open in the AstraVisual sample app right now, as JSON, and which step is playing.")]
    public string GetBoard()
    {
        if (_live.Board is not { } board)
            return "No board is open.";

        var playing = _live.Step is { } step ? $"Step {step} is playing (counting from 0)." : "The whole board shows; no step is playing.";

        return $"{playing}\n\n{_writer.Write(board)}";
    }

    /// <summary>What is wrong with a board, without showing it.</summary>
    [McpServerTool(Name = "check_board", ReadOnly = true), Description("Checks a board without showing it, and lists every problem at its path, written as a fix.")]
    public string CheckBoard([Description("The whole board, as a JSON object.")] JsonElement board)
    {
        var result = _checker.Check(board);

        if (result is ReadResult<BoardSpec>.Failed failed)
            return string.Join("\n", failed.Problems.Select(problem => $"{problem.Path}: {problem.Message}"));

        return "The board has no problems.";
    }

    /// <summary>Draws a board on every open page, piece by piece, if it checks.</summary>
    [McpServerTool(Name = "set_board"), Description("Replaces the board everyone sees in the AstraVisual sample app, drawing the new pieces one after another while people watch, and answers once it is drawn. The board is checked first; if anything is wrong, nothing changes and the problems come back at their paths.")]
    public async Task<string> SetBoard([Description("The whole board, as a JSON object.")] JsonElement board)
    {
        var result = _checker.Check(board);

        if (result is ReadResult<BoardSpec>.Failed failed)
            return "Nothing changed. Fix these and try again:\n" + string.Join("\n", failed.Problems.Select(problem => $"{problem.Path}: {problem.Message}"));

        if (result is not ReadResult<BoardSpec>.Read { Spec: var read })
            return "Nothing changed.";

        await _live.Draw(read);

        return $"The board now shows {read.Components.Count} components and {read.Steps?.Count ?? 0} steps.";
    }

    /// <summary>Plays a step on every open page.</summary>
    [McpServerTool(Name = "play_step"), Description("Plays one step of the board on every open page, moving the camera there, or shows the whole board.")]
    public string PlayStep([Description("The step to play, counting from 0, or null for the whole board.")] int? step)
    {
        var count = _live.Board?.Steps?.Count ?? 0;

        if (step is { } index && (index < 0 || index >= count))
            return $"There is no step {index}. The board has {count} steps, counted from 0.";

        _live.Play(step, null);

        return step is null ? "The whole board shows." : $"Step {step} is playing.";
    }
}
