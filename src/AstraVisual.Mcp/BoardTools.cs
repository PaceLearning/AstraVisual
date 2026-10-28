using System.ComponentModel;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Server;

namespace AstraVisual.Mcp;

/// <summary>
/// The MCP tools that let an AI work on an app's boards: read the guide written from each piece's descriptor, list,
/// create and delete boards, read and check one, find free room on it, warn about what looks wrong on it, and change
/// it, whole or a piece at a time. Every change is checked before it is saved, so a board that breaks a rule is never
/// kept. The app hosts the tools however it likes and says where boards live with an <see cref="IBoardStore"/>.
/// </summary>
/// <remarks>
/// Builds the tools over the boards in <paramref name="store"/>, describing them with <paramref name="guide"/>, checking
/// them with <paramref name="checker"/>, writing them with <paramref name="writer"/>, outlining them with
/// <paramref name="outline"/>, finding room on them with <paramref name="geometry"/>, warning about them with
/// <paramref name="linter"/> and deleting components with <paramref name="deleter"/>.
/// </remarks>
[McpServerToolType]
public sealed class BoardTools(IBoardStore store, BoardGuide guide, BoardChecker checker, BoardWriter writer, BoardOutline outline, BoardGeometry geometry, BoardLinter linter, BoardDeleter deleter)
{
    // How to use the tools together, after the guide.
    private const string Work = """
        ## Working on a board

        Use list_boards to find the board, then get_outline for a short summary of what is on it and where, and get_board
        when you need its whole JSON. Before you add a box, use find_space for a free place of its size, near the
        component it belongs with, and give it that place as its at, so it doesn't land on top of anything. For a small
        change, use the tools that change a piece at a time: add_components, update_component, remove_components,
        add_state, update_state, remove_state and move_state, which name a state by its id, or by its path such as
        states[2] when it has none, and add_handler and remove_handler; they keep everything else on the board as it is,
        including what a person drew meanwhile. To rewrite the whole board, change its JSON, check_board until it has no
        problems, then set_board. Keep the ids of things you don't mean to change, so lines, handlers and states that point
        at them still work. Every change is checked first, and nothing is saved while a problem is left. When you are done,
        use lint_board for what passes the checks but looks wrong, such as boxes on top of each other, a line through a
        box, or a state the reader can never reach, and fix each warning it gives.
        """;

    private readonly IBoardStore _store = store;
    private readonly BoardGuide _guide = guide;
    private readonly BoardChecker _checker = checker;
    private readonly BoardWriter _writer = writer;
    private readonly BoardOutline _outline = outline;
    private readonly BoardGeometry _geometry = geometry;
    private readonly BoardLinter _linter = linter;
    private readonly BoardDeleter _deleter = deleter;

    /// <summary>How to write a board with the app's pieces.</summary>
    [McpServerTool(Name = "get_guide", ReadOnly = true), Description("How to write an AstraVisual board with this app's pieces: the board's format, every component and step action it knows, what their fields mean, the events they raise and an example of each, and how states and handlers make the board react to the reader, with every event a handler can listen for. Read this before writing a board.")]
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

    /// <summary>A short outline of one board.</summary>
    [McpServerTool(Name = "get_outline", ReadOnly = true), Description("Gives back a short outline of a board, much smaller than its JSON: its title and canvas, each component's id, type, place and size and its own text, the board's own handlers, and each state's id, title, camera and actions, with its handlers in words under it, such as on answered from q is \"Ask again later\": shake components [cache], then go miss, and the states inside it indented under it. Read this first to see what is on a board and where; use get_board when you need the whole JSON.")]
    public async Task<string> GetOutline([Description("The board's id, from list_boards.")] string id, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        return _outline.Write(board);
    }

    /// <summary>A free place on a board for a new box.</summary>
    [McpServerTool(Name = "find_space", ReadOnly = true), Description("Finds a free place on a board for a new box of a size, so it doesn't land on top of anything: it overlaps no component, line, line label or stroke, and keeps 40 units clear of them and of the canvas edge. Without near it gives the free place nearest the top left; with near, the free place closest to that component. It stays inside the canvas when the box fits there, and otherwise goes just right of or below everything. Give the answer to the new component as its at.")]
    public async Task<string> FindSpace([Description("The board's id, from list_boards.")] string id, [Description("How wide the new box is, in board units.")] double width, [Description("How tall the new box is, in board units.")] double height, [Description("The id of a component to put the box close to, or null for the free place nearest the top left.")] string? near, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        if (width <= 0 || height <= 0)
            return "A box needs a width and a height above 0.";

        var layout = _geometry.Measure(board);

        if (near is not null && board.Components.All(component => component.Id != near))
            return $"There is no component '{near}' on board '{id}'. Use get_outline to find the ids, or give near as null.";

        if (near is not null && layout.Components.All(component => component.Id != near))
            return $"Component '{near}' isn't drawn on board '{id}', so there is no place to be near. Give another id, or near as null.";

        var space = _geometry.FindSpace(layout, new Size(width, height), near);
        Func<double, string> number = value => Math.Round(value).ToString(CultureInfo.InvariantCulture);
        var box = $"A {number(width)}x{number(height)} box";
        var at = $"{number(space.At.X)},{number(space.At.Y)}";
        var use = $"Use \"at\": {{ \"x\": {number(space.At.X)}, \"y\": {number(space.At.Y)} }}.";
        var close = near is null ? "the free place nearest the top left" : $"the free place closest to '{near}'";

        if (space.InCanvas)
            return $"{box} fits at {at}, {close}, {number(BoardGeometry.Margin)} units clear of everything on board '{id}'. {use}";

        if (board.Canvas is null)
            return $"{box} fits at {at}, just past everything on board '{id}', which grows to fit it. {use}";

        return $"{box} doesn't fit anywhere free inside the {number(layout.Canvas.Width)}x{number(layout.Canvas.Height)} canvas, so it goes past everything on board '{id}', at {at}. {use} Make the canvas at least {number(Math.Max(layout.Canvas.Width, space.At.X + width + BoardGeometry.Margin))}x{number(Math.Max(layout.Canvas.Height, space.At.Y + height + BoardGeometry.Margin))} so it shows.";
    }

    /// <summary>What looks wrong on a board that passes the checks.</summary>
    [McpServerTool(Name = "lint_board", ReadOnly = true), Description("Warns about what looks wrong on a saved board although it passes the checks: two boxes that overlap, a component past the canvas, a line that runs through a box it doesn't join, a line label sitting on a box, a state without a title, a state without a camera while its actions are about some components, a state the reader can never reach, a state that waits with no handler to move on, states the board goes round by itself with nothing for the reader to do, two handlers that both go somewhere on the same event, and a handler waiting on a done that comes at once. Each warning names the components, state or handler and is written as a fix. Use it after changing a board.")]
    public async Task<string> LintBoard([Description("The board's id, from list_boards.")] string id, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        var warnings = _linter.Lint(board);

        if (warnings.Count == 0)
            return "No warnings.";

        return string.Join("\n", warnings);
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

        return $"Saved board '{id}' with {read.Components.Count} components and {StateOrder.Find(read).Count} states to play.";
    }

    /// <summary>Starts a new, empty board.</summary>
    [McpServerTool(Name = "create_board"), Description("Starts a new, empty board under an id that isn't taken yet.")]
    public async Task<string> CreateBoard([Description("The new board's id, such as caching-explained.")] string id, [Description("The board's title, or null for none.")] string? title, CancellationToken cancellation)
    {
        if (await _store.GetAsync(id, cancellation) is not null)
            return $"There is already a board '{id}'. Pick another id, or work on that one.";

        if (!await _store.SaveAsync(id, new BoardSpec { Title = title, Components = [] }, cancellation))
            return $"Board '{id}' can't be kept here, so nothing was created.";

        return $"Created board '{id}'.";
    }

    /// <summary>Deletes a board.</summary>
    [McpServerTool(Name = "delete_board", Destructive = true), Description("Deletes a board and everything on it.")]
    public async Task<string> DeleteBoard([Description("The board's id, from list_boards.")] string id, CancellationToken cancellation)
    {
        if (!await _store.DeleteAsync(id, cancellation))
            return $"Board '{id}' wasn't deleted: there is no such board, or it can't be deleted here.";

        return $"Deleted board '{id}'.";
    }

    /// <summary>Adds components to a board.</summary>
    [McpServerTool(Name = "add_components"), Description("Adds components to a board, after the ones already on it. The board is checked with them first; problems come back at their paths in the board as it would be.")]
    public async Task<string> AddComponents([Description("The board's id, from list_boards.")] string id, [Description("The components to add, a JSON list of components as the guide describes them.")] JsonElement components, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            if (components.ValueKind != JsonValueKind.Array)
                return "The components to add need to be a JSON list.";

            var list = json["components"]!.AsArray();
            var first = list.Count;

            foreach (var component in components.EnumerateArray())
                list.Add(JsonNode.Parse(component.GetRawText()));

            return $"Added {list.Count - first} components, from components[{first}].";
        }, cancellation);
    }

    /// <summary>Changes some fields of one component.</summary>
    [McpServerTool(Name = "update_component"), Description("Changes some fields of one component, leaving the rest as they are. A field given null is taken away. A component's id can't change, since lines and states point at it.")]
    public async Task<string> UpdateComponent([Description("The board's id, from list_boards.")] string id, [Description("The id of the component to change.")] string component, [Description("The fields to change, as a JSON object, such as { \"label\": \"Redis\", \"colour\": \"red\" }.")] JsonElement fields, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var found = json["components"]!.AsArray().OfType<JsonObject>().FirstOrDefault(each => each["id"]?.GetValue<string>() == component);

            if (found is null)
                return $"There is no component '{component}' on board '{id}'.";

            if (fields.ValueKind != JsonValueKind.Object)
                return "The fields to change need to be a JSON object.";

            if (fields.TryGetProperty("id", out _))
                return "A component's id can't change. Remove it and add a new one instead.";

            foreach (var field in fields.EnumerateObject().Where(field => field.Value.ValueKind != JsonValueKind.Null))
                found[field.Name] = JsonNode.Parse(field.Value.GetRawText());

            foreach (var field in fields.EnumerateObject().Where(field => field.Value.ValueKind == JsonValueKind.Null))
                found.Remove(field.Name);

            return $"Changed component '{component}'.";
        }, cancellation);
    }

    /// <summary>Removes components, with whatever only made sense with them.</summary>
    [McpServerTool(Name = "remove_components", Destructive = true), Description("Removes components from a board, the way a person's Delete key does: lines anchored on them go too, and states and handlers stop pointing at them.")]
    public async Task<string> RemoveComponents([Description("The board's id, from list_boards.")] string id, [Description("The ids of the components to remove.")] string[] components, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        var missing = components.Where(each => board.Components.All(component => component.Id != each)).ToList();

        if (missing.Count > 0)
            return $"Nothing was removed: board '{id}' has no {string.Join(", ", missing.Select(each => $"'{each}'"))}.";

        var left = _deleter.Delete(board, components);
        var also = board.Components.Select(component => component.Id).Except(left.Components.Select(component => component.Id)).Except(components).ToList();

        if (!await _store.SaveAsync(id, left, cancellation))
            return $"Nothing was removed: board '{id}' can't be kept here.";

        if (also.Count == 0)
            return $"Removed {string.Join(", ", components)}.";

        return $"Removed {string.Join(", ", components)}, and with them {string.Join(", ", also)}.";
    }

    /// <summary>Adds a state to the board's own list of states or inside another state.</summary>
    [McpServerTool(Name = "add_state"), Description("Adds a state to the board's own list of states, or inside another state, at the end of that list or at a position counting from 0. Give it an id, so handlers can go to it. A state put inside one that had no states makes that one a parent, which is never current on its own.")]
    public async Task<string> AddState([Description("The board's id, from list_boards.")] string id, [Description("The state, as a JSON object as the guide describes it.")] JsonElement state, [Description("The state to put it inside, by its id, or by its path such as states[2] when it has none, or null for the board's own list.")] string? parent, [Description("Where the state goes in that list, counting from 0, or null for after the last one.")] int? position, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var inside = parent is null ? null : StateNodes.All(json).FirstOrDefault(each => each.Name == parent);
            var owner = inside?.State ?? json;
            var count = (owner["states"] as JsonArray)?.Count ?? 0;
            var at = position ?? count;
            var path = inside is null ? $"states[{at}]" : $"{inside.Path}.states[{at}]";
            var name = state.ValueKind == JsonValueKind.Object && state.TryGetProperty("id", out var given) && given.ValueKind == JsonValueKind.String ? given.GetString() : path;
            var where = inside is null ? "the board's own list" : $"'{inside.Name}'";

            if (state.ValueKind != JsonValueKind.Object)
                return "The state needs to be a JSON object.";

            if (parent is not null && inside is null)
                return StateNodes.Missing(json, id, parent);

            if (at < 0 || at > count)
                return $"A state can go at 0 to {count} in {where}, not {at}.";

            if (owner["states"] is not JsonArray)
                owner["states"] = new JsonArray();

            owner["states"]!.AsArray().Insert(at, JsonNode.Parse(state.GetRawText()));

            return $"Added state '{name}' to {where} at {at}.";
        }, cancellation);
    }

    /// <summary>Changes some fields of one state, at any depth.</summary>
    [McpServerTool(Name = "update_state"), Description("Changes some fields of one state, at any depth, such as its title, camera, actions, handlers or the states inside it, leaving the rest as they are. A field given null is taken away.")]
    public async Task<string> UpdateState([Description("The board's id, from list_boards.")] string id, [Description("The state to change, by its id, or by its path such as states[2] when it has none.")] string state, [Description("The fields to change, as a JSON object, such as { \"title\": \"On a miss\" }.")] JsonElement fields, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var found = StateNodes.All(json).FirstOrDefault(each => each.Name == state);

            if (found is null)
                return StateNodes.Missing(json, id, state);

            if (fields.ValueKind != JsonValueKind.Object)
                return "The fields to change need to be a JSON object.";

            foreach (var field in fields.EnumerateObject().Where(field => field.Value.ValueKind != JsonValueKind.Null))
                found.State[field.Name] = JsonNode.Parse(field.Value.GetRawText());

            foreach (var field in fields.EnumerateObject().Where(field => field.Value.ValueKind == JsonValueKind.Null))
                found.State.Remove(field.Name);

            return $"Changed state '{state}'.";
        }, cancellation);
    }

    /// <summary>Removes one state, at any depth, with the states inside it.</summary>
    [McpServerTool(Name = "remove_state", Destructive = true), Description("Removes one state, at any depth, with the states inside it; the components stay. A handler that still goes to it fails the check, so change or remove that handler first.")]
    public async Task<string> RemoveState([Description("The board's id, from list_boards.")] string id, [Description("The state to remove, by its id, or by its path such as states[2] when it has none.")] string state, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var found = StateNodes.All(json).FirstOrDefault(each => each.Name == state);

            if (found is null)
                return StateNodes.Missing(json, id, state);

            found.List.RemoveAt(found.Place);

            // A parent left with no states inside it goes back to being a state the board stops at.
            if (found.List.Count == 0)
                found.List.Parent?.AsObject().Remove("states");

            return $"Removed state '{state}'.";
        }, cancellation);
    }

    /// <summary>Moves one state to another place, in its own list or in another.</summary>
    [McpServerTool(Name = "move_state"), Description("Moves one state, with the states inside it, to another place: in the board's own list or inside another state, at a position counting from 0. The order of the lists is the order Next plays the states in when no handler goes elsewhere.")]
    public async Task<string> MoveState([Description("The board's id, from list_boards.")] string id, [Description("The state to move, by its id, or by its path such as states[2] when it has none.")] string state, [Description("The state to move it inside, by its id or path, or null for the board's own list.")] string? parent, [Description("Where it goes in that list once it is taken out of its old place, counting from 0, or null for after the last one.")] int? position, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var all = StateNodes.All(json);
            var moving = all.FirstOrDefault(each => each.Name == state);
            var inside = parent is null ? null : all.FirstOrDefault(each => each.Name == parent);
            var owner = inside?.State ?? json;
            var target = owner["states"] as JsonArray;
            // Taking the state out first leaves one place fewer when it stays in the same list.
            var room = (target?.Count ?? 0) - (moving is not null && ReferenceEquals(target, moving.List) ? 1 : 0);
            var at = position ?? room;
            var where = inside is null ? "the board's own list" : $"'{inside.Name}'";

            if (moving is null)
                return StateNodes.Missing(json, id, state);

            if (parent is not null && inside is null)
                return StateNodes.Missing(json, id, parent);

            if (inside is not null && (ReferenceEquals(inside.State, moving.State) || inside.Path.StartsWith($"{moving.Path}.", StringComparison.Ordinal)))
                return $"State '{state}' can't move inside itself or a state inside it.";

            if (at < 0 || at > room)
                return $"A state can move to 0 to {room} in {where}, not {at}.";

            moving.List.RemoveAt(moving.Place);

            if (moving.List.Count == 0)
                moving.List.Parent?.AsObject().Remove("states");

            if (owner["states"] is not JsonArray)
                owner["states"] = new JsonArray();

            owner["states"]!.AsArray().Insert(at, moving.State);

            return $"Moved state '{state}' to {where} at {at}.";
        }, cancellation);
    }

    /// <summary>Adds a handler to a state or to the board.</summary>
    [McpServerTool(Name = "add_handler"), Description("Adds a handler to a state, at any depth, or to the board, whose handlers are heard in every state, at the end of its list or at a position counting from 0. Every handler that fits an event runs its do; of those with a go, the nearest one moves the board, and within one list the first written.")]
    public async Task<string> AddHandler([Description("The board's id, from list_boards.")] string id, [Description("The handler, as a JSON object as the guide describes it, such as { \"event\": \"clicked\", \"from\": \"cache\", \"go\": \"cache-first\" }.")] JsonElement handler, [Description("The state to add it to, by its id, or by its path such as states[2] when it has none, or null for the board's own handlers.")] string? state, [Description("Where it goes in that list of handlers, counting from 0, or null for after the last one.")] int? position, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var found = state is null ? null : StateNodes.All(json).FirstOrDefault(each => each.Name == state);
            var owner = found?.State ?? json;
            var count = (owner["on"] as JsonArray)?.Count ?? 0;
            var at = position ?? count;
            var where = found is null ? "the board" : $"state '{found.Name}'";

            if (handler.ValueKind != JsonValueKind.Object)
                return "The handler needs to be a JSON object, such as { \"event\": \"clicked\", \"from\": \"cache\", \"go\": \"next\" }.";

            if (state is not null && found is null)
                return StateNodes.Missing(json, id, state);

            if (at < 0 || at > count)
                return $"A handler can go at 0 to {count} in {where}, not {at}.";

            if (owner["on"] is not JsonArray)
                owner["on"] = new JsonArray();

            owner["on"]!.AsArray().Insert(at, JsonNode.Parse(handler.GetRawText()));

            return $"Added handler {at} to {where}.";
        }, cancellation);
    }

    /// <summary>Removes one handler from a state or from the board.</summary>
    [McpServerTool(Name = "remove_handler", Destructive = true), Description("Removes one handler from a state, at any depth, or from the board, by its position in that list of handlers, counting from 0, as get_outline lists them.")]
    public async Task<string> RemoveHandler([Description("The board's id, from list_boards.")] string id, [Description("The state the handler is in, by its id, or by its path such as states[2] when it has none, or null for the board's own handlers.")] string? state, [Description("The handler's position in that list, counting from 0.")] int handler, CancellationToken cancellation)
    {
        return await Edit(id, json =>
        {
            var found = state is null ? null : StateNodes.All(json).FirstOrDefault(each => each.Name == state);
            var owner = found?.State ?? json;
            var on = owner["on"] as JsonArray;
            var count = on?.Count ?? 0;
            var where = found is null ? "the board" : $"state '{found.Name}'";

            if (state is not null && found is null)
                return StateNodes.Missing(json, id, state);

            if (on is null || handler < 0 || handler >= count)
                return $"There is no handler {handler}: {where} has {count} {(count == 1 ? "handler" : "handlers")}, counted from 0.";

            on.RemoveAt(handler);

            if (on.Count == 0)
                owner.Remove("on");

            return $"Removed handler {handler} from {where}.";
        }, cancellation);
    }

    // Every change to a piece of a board goes through here: the board is read as JSON, changed, checked whole, and saved
    // only when it passes. The change gives back what it did, or why it couldn't, which comes back as it is when the
    // board didn't change.
    private async Task<string> Edit(string id, Func<JsonObject, string> change, CancellationToken cancellation)
    {
        var board = await _store.GetAsync(id, cancellation);

        if (board is null)
            return $"There is no board '{id}'. Use list_boards to find the ids.";

        var json = JsonNode.Parse(_writer.Write(board))!.AsObject();
        var before = json.ToJsonString();
        var done = change(json);
        var after = json.ToJsonString();

        if (after == before)
            return done;

        using var document = JsonDocument.Parse(after);
        var result = _checker.Check(document.RootElement);

        if (result is ReadResult<BoardSpec>.Failed failed)
            return "Nothing was saved. Fix these and try again:\n" + string.Join("\n", failed.Problems.Select(problem => $"{problem.Path}: {problem.Message}"));

        if (result is not ReadResult<BoardSpec>.Read { Spec: var read } || !await _store.SaveAsync(id, read, cancellation))
            return $"Nothing was saved: board '{id}' can't be kept here.";

        return done;
    }
}
