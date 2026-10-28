using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads a board and checks it in one call: reading first, then each component's, step action's and handler match's own
/// rules, then the board's rules, with every problem in one list.
/// </summary>
/// <remarks>Builds the checker from the reader, the board rules and the catalogs that hold each piece's rules.</remarks>
public sealed class BoardChecker(BoardReader reader, BoardValidator validator, ComponentCatalog componentsCatalog, StepActionCatalog stepActionsCatalog, EventCatalog eventsCatalog)
{

    /// <summary>
    /// Reads and checks a board, giving it back when nothing is wrong, or everything that is wrong. When the board
    /// cannot be read, only the reading problems come back, because there is nothing to check yet.
    /// </summary>
    public ReadResult<BoardSpec> Check(JsonElement json)
    {
        var read = reader.Read(json);

        if (read is not ReadResult<BoardSpec>.Read { Spec: var board })
            return read;

        var problems = new List<Problem>();

        for (var i = 0; i < board.Components.Count; i++)
            problems.AddRange(componentsCatalog.Validate(board.Components[i], $"components[{i}]"));

        foreach (var (action, path) in StateTree.Actions(board))
            problems.AddRange(stepActionsCatalog.Validate(action, path));

        // A match is checked by the registration of its event, which knows the match's own rules.
        foreach (var (handler, path) in StateTree.Handlers(board).Where(each => each.Handler.Match is not null))
            problems.AddRange(eventsCatalog.Find(handler.Event)?.ValidateMatch(handler.Match!, JsonPaths.Property(path, "match")) ?? []);

        problems.AddRange(validator.Validate(board).Errors.Select(failure => new Problem(JsonPaths.Validation("", failure.PropertyName), failure.ErrorMessage)));

        if (problems.Count > 0)
            return ReadResult<BoardSpec>.Fail(problems);

        return board;
    }
}
