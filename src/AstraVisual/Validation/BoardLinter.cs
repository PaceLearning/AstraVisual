using System.Globalization;

namespace AstraVisual;

/// <summary>
/// Finds what looks wrong on a board that passes every check: boxes on top of each other, something past the canvas,
/// a line running through a box or with its label on one, and states without a title or a camera. Each warning names the
/// components or state it is about and is written as a fix. It measures the board with <see cref="BoardGeometry"/>, the
/// way the board draws it, and reads each piece through the registration it was read with.
/// </summary>
/// <remarks>
/// Builds the linter, which measures boards with <paramref name="geometry"/>, reads lines with <paramref name="components"/>
/// and step actions with <paramref name="stepActions"/>.
/// </remarks>
public sealed class BoardLinter(BoardGeometry geometry, ComponentCatalog components, StepActionCatalog stepActions)
{
    private readonly BoardGeometry _geometry = geometry;
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;

    /// <summary>
    /// The warnings for <paramref name="board"/>, or none when nothing looks wrong. Two boxes that overlap, even one wholly
    /// on top of the other, give a warning with a free place to move the later one to. So does a component that reaches
    /// past the board's own canvas, a line whose path runs through a box that isn't one of its ends, a line label on a
    /// box, and, among the states the board stops at in its default order, a state without a title and, on a board with
    /// more than one of them, a state without a camera of its own or from a parent whose actions are about components. A
    /// state is named by its id, or by its path when it has none. A state that shows nothing new is fine.
    /// </summary>
    public IReadOnlyList<string> Lint(BoardSpec board)
    {
        var layout = _geometry.Measure(board);
        var boxes = layout.Components.Where(each => each.Kind == PlacedKind.Box).ToList();
        var states = StateOrder.Find(board);
        var ends = board.Components.Select(component => (component.Id, Line: _components.Find(component)?.FindLine(component)))
            .Where(each => each.Line is not null)
            .DistinctBy(each => each.Id)
            .ToDictionary(each => each.Id, each => new[] { each.Line!.From, each.Line.To }.OfType<Anchor.OnComponent>().Select(anchor => anchor.Id).ToHashSet(StringComparer.Ordinal), StringComparer.Ordinal);
        Func<double, string> number = value => Math.Round(value).ToString(CultureInfo.InvariantCulture);
        Func<IReadOnlyList<string>, string> list = items => items.Count < 2 ? string.Concat(items) : $"{string.Join(", ", items.Take(items.Count - 1))} and {items[^1]}";
        Func<IEnumerable<string>, string> names = ids => list([.. ids.Select(id => $"'{id}'")]);
        Func<Box, Box, bool> overlap = (a, b) => a.X < b.X + b.Width && b.X < a.X + a.Width && a.Y < b.Y + b.Height && b.Y < a.Y + a.Height;
        Func<Box, Box, bool> holds = (outer, inner) => inner.X >= outer.X && inner.Y >= outer.Y && inner.X + inner.Width <= outer.X + outer.Width && inner.Y + inner.Height <= outer.Y + outer.Height;
        // Whether the straight run from a to b goes through the inside of box, clipped to the box the way Liang and
        // Barsky do; a run that only touches an edge or a corner doesn't.
        Func<Point, Point, Box, bool> crosses = (a, b, box) =>
        {
            var dx = b.X - a.X;
            var dy = b.Y - a.Y;
            (double Toward, double Room)[] sides = [(-dx, a.X - box.X), (dx, box.X + box.Width - a.X), (-dy, a.Y - box.Y), (dy, box.Y + box.Height - a.Y)];
            var enter = sides.Where(side => side.Toward < 0).Select(side => side.Room / side.Toward).Append(0).Max();
            var leave = sides.Where(side => side.Toward > 0).Select(side => side.Room / side.Toward).Append(1).Min();

            return sides.All(side => side.Toward != 0 || side.Room > 0) && leave - enter > 1e-9;
        };

        // The later of two boxes is drawn on top, so it is the one to move, near the one it covers.
        var overlaps = boxes.SelectMany((under, i) => boxes.Skip(i + 1).Where(over => overlap(under.Box, over.Box)).Select(over =>
        {
            var rest = layout with { Components = [.. layout.Components.Where(each => each.Id != over.Id)] };
            var free = _geometry.FindSpace(rest, new Size(over.Box.Width, over.Box.Height), under.Id);
            var how = holds(under.Box, over.Box) ? $"'{over.Id}' sits wholly on top of '{under.Id}'" : holds(over.Box, under.Box) ? $"'{over.Id}' wholly covers '{under.Id}'" : $"'{under.Id}' and '{over.Id}' overlap";
            var move = free.InCanvas || board.Canvas is null ? $"Move '{over.Id}' to a free place, such as {number(free.At.X)},{number(free.At.Y)}" : $"Move '{over.Id}' off '{under.Id}', making the canvas bigger if there is no room";

            return $"{how}, so one hides the other. {move}.";
        }));

        IEnumerable<string> outside = board.Canvas is not { } canvas ? [] : layout.Components.Select(each =>
        {
            IReadOnlyList<Box> parts = [each.Box, .. each.Label is null ? Array.Empty<Box>() : [each.Label]];
            var right = parts.Max(part => part.X + part.Width);
            var bottom = parts.Max(part => part.Y + part.Height);
            IReadOnlyList<string> edges =
            [
                .. parts.Min(part => part.X) < 0 ? ["left"] : Array.Empty<string>(),
                .. parts.Min(part => part.Y) < 0 ? ["top"] : Array.Empty<string>(),
                .. right > canvas.Width ? ["right"] : Array.Empty<string>(),
                .. bottom > canvas.Height ? ["bottom"] : Array.Empty<string>(),
            ];

            if (edges.Count == 0)
                return null;

            var grow = right > canvas.Width || bottom > canvas.Height ? $", or make the canvas at least {number(Math.Ceiling(Math.Max(canvas.Width, right + BoardGeometry.Margin)))}x{number(Math.Ceiling(Math.Max(canvas.Height, bottom + BoardGeometry.Margin)))}" : "";

            return $"'{each.Id}' reaches past the canvas's {list(edges)} {(edges.Count == 1 ? "edge" : "edges")}, so part of it doesn't show. Move it inside the {number(canvas.Width)}x{number(canvas.Height)} canvas{grow}.";
        }).OfType<string>();

        var lines = layout.Components.Where(each => each.Kind == PlacedKind.Line).ToList();
        var through = lines.Select(line =>
        {
            IReadOnlyList<Point> path = line.Path ?? [];
            var own = ends.GetValueOrDefault(line.Id) ?? [];
            var hit = boxes.Where(box => !own.Contains(box.Id) && path.Zip(path.Skip(1)).Any(run => crosses(run.First, run.Second, box.Box))).Select(box => box.Id).ToList();

            return hit.Count == 0 ? null : $"Line '{line.Id}' runs through {names(hit)}, which it doesn't join. Give it a via that bends it around, or move {names(hit)} off its path.";
        }).OfType<string>();

        var labels = lines.Where(line => line.Label is not null).Select(line =>
        {
            var under = boxes.Where(box => overlap(line.Label!, box.Box)).Select(box => box.Id).ToList();

            return under.Count == 0 ? null : $"The label of line '{line.Id}' sits on {names(under)}. Give '{line.Id}' a via that puts its label in a clear place, or move {names(under)} away from it.";
        }).OfType<string>();

        var untitled = states.Select(state => state.Spec.Title is null ? $"State '{state.Name}' has no title. Give it one, so the presentation outline can name it." : null).OfType<string>();

        // A state without a camera, of its own or from a parent, shows the whole board, which is what an overview wants,
        // so it only looks wrong while its actions are about some components.
        IEnumerable<string> uncamera = states.Count < 2 ? [] : states.Select(state =>
        {
            var framing = state.Framing;
            var about = state.Actions.SelectMany(playing => _stepActions.FindReferences(playing.Action, "")).Select(reference => reference.Id).Distinct(StringComparer.Ordinal).ToList();

            return framing.Camera is { Count: > 0 } || framing.CameraAreas is { Count: > 0 } || about.Count == 0 ? null : $"State '{state.Name}' has no camera, so it shows the whole board while its actions are about {names(about)}. Give it a camera, such as [{string.Join(", ", about.Select(id => $"\"{id}\""))}].";
        }).OfType<string>();

        return [.. overlaps, .. outside, .. through, .. labels, .. untitled, .. uncamera];
    }
}
