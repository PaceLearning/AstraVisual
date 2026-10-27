using System.Globalization;
using System.Text;
using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Writes a short outline of a board for the AI, much smaller than its JSON: the title and canvas, one line for each
/// component saying what it is, where it is and its own text, and one line for each step saying what it frames and does.
/// It reads each piece through the registration it was read with, so it knows every app's pieces without naming any.
/// </summary>
/// <remarks>
/// Builds the outline, which measures boards with <paramref name="geometry"/>, reads components with
/// <paramref name="components"/> and step actions with <paramref name="stepActions"/>.
/// </remarks>
public sealed class BoardOutline(BoardGeometry geometry, ComponentCatalog components, StepActionCatalog stepActions)
{
    // How many characters of a text field the outline keeps.
    private const int TextLength = 40;

    private readonly BoardGeometry _geometry = geometry;
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;

    /// <summary>
    /// The outline of <paramref name="board"/>. A component is placed at its <c>at</c> and sized by its size or its type's
    /// default size, a box without <c>at</c> where the board lays it out, a line between its ends, and a stroke by the box
    /// around its points. Text fields are cut to about 40 characters, and a component or step action whose type isn't
    /// registered is left out.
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
        var steps = board.Steps ?? [];
        var outline = new StringBuilder();
        var layout = _geometry.Measure(board);

        outline.AppendLine($"{title} {canvas}, with {board.Components.Count} components and {steps.Count} steps.");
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

        outline.AppendLine();
        outline.AppendLine(steps.Count == 0 ? "No steps." : "Steps:");

        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            IReadOnlyList<string> framed = [.. step.Camera ?? [], .. (step.CameraAreas ?? []).Select(area => $"{number(area.X)},{number(area.Y)} {number(area.Width)}x{number(area.Height)}")];
            var camera = framed.Count > 0 ? $"camera [{string.Join(", ", framed)}]" : "camera on the whole board";
            var notes = step.Notes is null ? "" : $", notes {Cut(step.Notes)}";
            var actions = (step.Actions ?? []).Select(action => (Action: action, Registration: _stepActions.Find(action)))
                .Select(each => (each.Action, each.Registration, Json: each.Registration?.Write(each.Action)))
                .Where(each => each.Registration is not null && each.Json is not null)
                .Select(each =>
                {
                    var references = each.Registration!.FindReferences(each.Action, "").Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);
                    // A view placed at a point is written as one, the way a place on a component is written as its id.
                    var at = each.Registration.FindPlace(each.Action) is { At: Anchor.AtPoint { Point: var point }, AtPath: var path } ? [$"{path} {number(point.X)},{number(point.Y)}"] : Array.Empty<string>();
                    IReadOnlyList<string> fields = [.. at, .. Fields(each.Json!.Value, references, new HashSet<string>())];

                    return fields.Count == 0 ? each.Registration.Name : $"{each.Registration.Name} {string.Join(", ", fields)}";
                })
                .ToList();
            var does = actions.Count == 0 ? "" : $": {string.Join("; ", actions)}";
            var hold = step.Hold is { } milliseconds ? $", hold {milliseconds}ms" : "";

            outline.AppendLine($"- {i} {(step.Title is null ? "untitled" : Cut(step.Title))}, {camera}{notes}{hold}{does}");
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
