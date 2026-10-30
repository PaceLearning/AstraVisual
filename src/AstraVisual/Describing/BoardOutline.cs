using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Writes a short outline of a board for the AI, much smaller than its JSON: the title and canvas, one line for each
/// component saying what it is, where it is and its own text, the board's own handlers, and one line for each state, at
/// every depth and indented under its parent, saying what it frames and does, with its handlers in words under it.
/// It reads each piece through the registration it was read with, so it knows every app's pieces without naming any.
/// </summary>
/// <remarks>
/// Builds the outline, which measures boards with <paramref name="geometry"/>, reads components with
/// <paramref name="components"/>, step actions with <paramref name="stepActions"/> and handlers' matches with
/// <paramref name="events"/>.
/// </remarks>
public sealed class BoardOutline(BoardGeometry geometry, ComponentCatalog components, StepActionCatalog stepActions, EventCatalog events)
{
    // How many characters of a text field the outline keeps.
    private const int TextLength = 40;

    private readonly BoardGeometry _geometry = geometry;
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;
    private readonly EventCatalog _events = events;

    /// <summary>
    /// The outline of <paramref name="board"/>. A component is placed at its <c>at</c> and sized by its size or its type's
    /// default size, a box without <c>at</c> where the board lays it out, a line between its ends, and a stroke by the box
    /// around its points. A state is named by its id, or by its path when it has none, and says whether it waits and how
    /// many child states it has. Each handler, the board's and each state's, is a line in words, such as
    /// <c>on answered from q is "Ask again later": shake components [cache], then go miss</c>. An action is written with
    /// its id. Text fields are cut to about 40 characters, and a component or step action whose type isn't registered is
    /// left out.
    /// </summary>
    public string Write(BoardSpec board)
    {
        Func<double, string> number = value => Math.Round(value).ToString(CultureInfo.InvariantCulture);
        Func<Anchor, string> end = anchor => anchor switch
        {
            Anchor.OnComponent on => on.Written,
            Anchor.AtPoint { Point: var point } => $"{number(point.X)},{number(point.Y)}",
            _ => "",
        };
        var title = board.Title is null ? "An untitled board" : $"\"{board.Title}\"";
        var canvas = board.Canvas is { } size ? $"on a {number(size.Width)}x{number(size.Height)} canvas" : "on an open canvas";
        var drawable = board.Drawable == true ? " readers may draw on" : "";
        var states = StateTree.States(board);
        var listening = board.On is { Count: > 0 } on ? $", and {on.Count} board {(on.Count == 1 ? "handler" : "handlers")} heard in every state" : "";
        var outline = new StringBuilder();
        var layout = _geometry.Measure(board);

        outline.AppendLine($"{title} {canvas}{drawable}, with {board.Components.Count} components and {states.Count} states{listening}.");
        outline.AppendLine();
        outline.AppendLine(board.Components.Count == 0 ? "No components." : "Components:");

        foreach (var component in board.Components)
        {
            var registration = _components.Find(component);

            if (registration?.Write(component) is not { } json)
                continue;

            var line = registration.FindLine(component);
            var points = registration.FindStroke(component);
            var box = component.Size ?? registration.DefaultSize;
            var sized = box is null ? "" : $" size {number(box.Width)}x{number(box.Height)}";
            var placed = layout.Components.FirstOrDefault(each => each.Id == component.Id)?.Box;
            var place = (line, points, component.At) switch
            {
                ({ } between, _, _) => $"from {end(between.From)} to {end(between.To)}{(between.Curve is { } curve ? $" through {string.Join(" ", curve.Select(point => $"{number(point.X)},{number(point.Y)}"))}" : between.Via is { } via ? $" via {number(via.X)},{number(via.Y)}" : "")}{(between.Dashed ? ", dashed" : "")}",
                (_, { Count: > 0 } through, _) => $"{through.Count} points in {number(through.Min(point => point.X))},{number(through.Min(point => point.Y))} {number(through.Max(point => point.X) - through.Min(point => point.X))}x{number(through.Max(point => point.Y) - through.Min(point => point.Y))}",
                (_, { }, _) => "no points",
                (_, _, { } at) => $"at {number(at.X)},{number(at.Y)}{sized}",
                _ when placed is not null => $"laid out by the board at {number(placed.X)},{number(placed.Y)}{sized}",
                _ => "not drawn, since it has no place and no view",
            };
            HashSet<string> skipped = ["id", "at", "size", "colour", .. line is null ? Array.Empty<string>() : [line.FromPath, line.ToPath]];
            var references = registration.FindReferences(component, "").Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);
            IReadOnlyList<string> parts = [place, .. component.Colour is { } colour ? [$"colour {colour.ToString().ToLowerInvariant()}"] : Array.Empty<string>(), .. Fields(json, references, skipped)];

            outline.AppendLine($"- {component.Id}: {registration.Name} {string.Join(", ", parts)}");
        }

        // Each step action in words, such as highlight components [cache], leaving out one whose type isn't registered.
        Func<IReadOnlyList<StepActionSpec>?, IReadOnlyList<string>> actions = list => [.. (list ?? []).Select(action => (Action: action, Registration: _stepActions.Find(action)))
            .Select(each => (each.Action, each.Registration, Json: each.Registration?.Write(each.Action)))
            .Where(each => each.Registration is not null && each.Json is not null)
            .Select(each =>
            {
                var references = each.Registration!.FindReferences(each.Action, "").Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);
                // A view placed at a point is written as one, the way a place on a component is written as its id.
                var at = each.Registration.FindPlace(each.Action) is { At: Anchor.AtPoint { Point: var point }, AtPath: var path } ? [$"{path} {number(point.X)},{number(point.Y)}"] : Array.Empty<string>();
                var id = each.Action.Id is { } named ? [$"id {named}"] : Array.Empty<string>();
                IReadOnlyList<string> fields = [.. id, .. at, .. Fields(each.Json!.Value, references, new HashSet<string> { "id" })];

                return fields.Count == 0 ? each.Registration.Name : $"{each.Registration.Name} {string.Join(", ", fields)}";
            })];

        // Each handler in words, such as on answered from q is "Ask again later": shake components [cache], then go miss.
        // A match is written field by field from the JSON its event writes it as.
        Func<HandlerSpec, string> handled = handler =>
        {
            var match = handler.Match is null ? null : _events.Find(handler.Event)?.WriteMatch(handler.Match);
            IReadOnlyList<string> fits = match is { ValueKind: JsonValueKind.Object } written ? [.. written.EnumerateObject().Where(field => field.Value.ValueKind != JsonValueKind.Null).Select(field => field.Value.ValueKind == JsonValueKind.String ? $"{field.Name} {Cut(field.Value.GetString()!)}" : $"{field.Name} {field.Value.GetRawText()}")] : [];
            var does = actions(handler.Do);
            var go = handler.Go is null ? null : $"go {handler.Go}{(handler.After is { } after ? $" after {after}ms" : "")}";
            IReadOnlyList<string> reaction = [.. does.Count == 0 ? Array.Empty<string>() : [string.Join("; ", does)], .. go is null ? Array.Empty<string>() : [does.Count == 0 ? go : $"then {go}"]];

            return $"on {handler.Event}{(handler.From is { } from ? $" from {from}" : "")}{(fits.Count == 0 ? "" : $" {string.Join(", ", fits)}")}: {string.Join(", ", reaction)}";
        };

        if (board.On is { Count: > 0 } heardEverywhere)
        {
            outline.AppendLine();
            outline.AppendLine("Heard in every state:");

            foreach (var handler in heardEverywhere)
                outline.AppendLine($"- {handled(handler)}");
        }

        outline.AppendLine();
        outline.AppendLine(states.Count == 0 ? "No states." : "States:");

        foreach (var (state, path, depth) in states)
        {
            var indent = new string(' ', (depth - 1) * 2);
            var parent = state.States is { Count: > 0 };
            IReadOnlyList<string> framed = [.. state.Camera ?? [], .. (state.CameraAreas ?? []).Select(area => $"{number(area.X)},{number(area.Y)} {number(area.Width)}x{number(area.Height)}")];
            var camera = framed.Count > 0 ? $"camera [{string.Join(", ", framed)}]" : parent || depth > 1 ? "no camera of its own" : "camera on the whole board";
            var notes = state.Notes is null ? "" : $", notes {Cut(state.Notes)}";
            var started = actions(state.Actions);
            var does = started.Count == 0 ? "" : $": {string.Join("; ", started)}";
            var hold = state.Hold is { } milliseconds ? $", hold {milliseconds}ms" : "";
            var wait = state.Wait == true ? ", waits" : "";
            var inside = parent ? $", holding {state.States!.Count} {(state.States.Count == 1 ? "state" : "states")}" : "";

            outline.AppendLine($"{indent}- {state.Id ?? path} {(state.Title is null ? "untitled" : Cut(state.Title))}, {camera}{notes}{hold}{wait}{inside}{does}");

            foreach (var handler in state.On ?? [])
                outline.AppendLine($"{indent}    {handled(handler)}");
        }

        return outline.ToString();
    }

    // The short form of a piece's own fields, written as name and value, such as label "Cache" or components [app, cache]:
    // every text field and every field of component ids, leaving out the fields in skipped and any other kind of value.
    private static IEnumerable<string> Fields(JsonElement json, IReadOnlySet<string> references, IReadOnlySet<string> skipped)
    {
        foreach (var property in json.EnumerateObject().Where(property => !skipped.Contains(property.Name)))
        {
            var items = property.Value.ValueKind == JsonValueKind.Array ? property.Value.EnumerateArray().ToList() : [];
            var ids = items.Count > 0 && items.Select((item, i) => item.ValueKind == JsonValueKind.String && references.Contains($"{property.Name}[{i}]")).All(each => each);

            if (property.Value.ValueKind == JsonValueKind.String && references.Contains(property.Name))
                yield return $"{property.Name} {property.Value.GetString()}";

            if (property.Value.ValueKind == JsonValueKind.String && !references.Contains(property.Name))
                yield return $"{property.Name} {Cut(property.Value.GetString()!)}";

            if (ids)
                yield return $"{property.Name} [{string.Join(", ", items.Select(item => item.GetString()))}]";
        }
    }

    // A text in quotes on one line, cut to about 40 characters with an ellipsis.
    private static string Cut(string text)
    {
        var flat = string.Join(' ', text.Split((char[])['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        return flat.Length <= TextLength ? $"\"{flat}\"" : $"\"{flat[..(TextLength - 1)].TrimEnd()}…\"";
    }
}
