using System.Globalization;

namespace AstraVisual;

/// <summary>
/// Finds what looks wrong on a board that passes every check: boxes on top of each other, something past the canvas,
/// a line running through a box or with its label on one, states without a title or a camera, and a graph of states the
/// reader can get lost in: a state nothing leads to, a wait with no way on, a loop with nothing to do, two handlers that
/// both want to move the board, and a chain on a done that won't wait. Each warning names the components, state or
/// handler it is about and is written as a fix. It measures the board with <see cref="BoardGeometry"/>, the way the board
/// draws it, and reads each piece through the registration it was read with.
/// </summary>
/// <remarks>
/// Builds the linter, which measures boards with <paramref name="geometry"/>, reads lines with <paramref name="components"/>,
/// step actions with <paramref name="stepActions"/> and handlers' events with <paramref name="events"/>.
/// </remarks>
public sealed class BoardLinter(BoardGeometry geometry, ComponentCatalog components, StepActionCatalog stepActions, EventCatalog events)
{
    private readonly BoardGeometry _geometry = geometry;
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;
    private readonly EventCatalog _events = events;

    /// <summary>
    /// The warnings for <paramref name="board"/>, or none when nothing looks wrong. Two boxes that overlap, even one wholly
    /// on top of the other, give a warning with a free place to move the later one to. So does a component that reaches
    /// past the board's own canvas, a line whose path runs through a box that isn't one of its ends, a line label on a
    /// box, and, among the states the board stops at in its default order, a state without a title and, on a board with
    /// more than one of them, a state without a camera of its own or from a parent whose actions are about components. A
    /// state is named by its id, or by its path when it has none. A state that shows nothing new is fine. For the graph,
    /// it warns about a state the reader can't reach from the first one by Next or by any handler's go, a state that
    /// waits while no handler in it, its parents or the board goes anywhere on anything but next, states the board goes
    /// round by itself, by holds and handlers for entered, with nothing in any of them for the reader to click or answer,
    /// two handlers with a go that can fit the same event, since only the nearer one moves the board, and a handler
    /// waiting on done from an action whose registration doesn't report done, unless it waits by an after of its own.
    /// A handler is named by its path, such as <c>states[2].on[1]</c>.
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

        // The graph of the states the board stops at, each known by its place in the default order. A go to a parent lands
        // on the first state inside it.
        var paths = StateTree.States(board).Where(each => each.State.Id is not null).DistinctBy(each => each.State.Id).ToDictionary(each => each.State.Id!, each => each.Path, StringComparer.Ordinal);
        Func<int, string, int?> landing = (at, go) => go switch
        {
            "next" => at + 1 < states.Count ? at + 1 : null,
            "back" or "end" => null,
            _ when paths.TryGetValue(go, out var path) => states.Select((state, place) => (state.Path, Place: place)).Where(each => each.Path == path || each.Path.StartsWith($"{path}.", StringComparison.Ordinal)).Select(each => (int?)each.Place).FirstOrDefault(),
            _ => null,
        };
        Func<HandlerSpec, Type?> kind = handler => _events.Find(handler.Event)?.Event;

        // The handlers heard while each state is current, nearest first: its own, each parent's from the innermost out, then
        // the board's.
        var heard = states.Select(state => (IReadOnlyList<(HandlerSpec Handler, string Path)>)
        [
            .. (state.Spec.On ?? []).Select((handler, k) => (handler, $"{state.Path}.on[{k}]")),
            .. state.Parents.Reverse().SelectMany(parent => (parent.Spec.On ?? []).Select((handler, k) => (handler, $"{parent.Path}.on[{k}]"))),
            .. (board.On ?? []).Select((handler, k) => (handler, $"on[{k}]")),
        ]).ToList();

        // Next goes where the nearest handler for next with a go says, or else to the following state.
        Func<int, int?> onNext = at => heard[at].FirstOrDefault(each => kind(each.Handler) == typeof(Next) && each.Handler.Go is not null) is { Handler.Go: { } go } ? landing(at, go) : at + 1 < states.Count ? at + 1 : null;

        // Where the reader can take the board from each state: on with Next unless it waits, and wherever any other
        // handler goes.
        var moves = states.Select((state, at) => (IReadOnlyList<int>)
        [
            .. state.Spec.Wait == true || onNext(at) is not { } next ? Array.Empty<int>() : [next],
            .. heard[at].Where(each => each.Handler.Go is not null && kind(each.Handler) != typeof(Next)).Select(each => landing(at, each.Handler.Go!)).OfType<int>(),
        ]).ToList();

        // Where the board goes from each state by itself: on when a hold runs out, which raises next, and wherever a handler
        // for entered from the state, or from a parent entered with it, goes.
        var drifts = states.Select((state, at) => (IReadOnlyList<int>)
        [
            .. state.Spec.Hold is null || state.Spec.Wait == true || onNext(at) is not { } next ? Array.Empty<int>() : [next],
            .. heard[at].Where(each => each.Handler.Go is not null && kind(each.Handler) == typeof(Entered) && (each.Handler.From is null || each.Handler.From == state.Spec.Id || state.Parents.Any(parent => parent.EnteredHere && parent.Spec.Id == each.Handler.From))).Select(each => landing(at, each.Handler.Go!)).OfType<int>(),
        ]).ToList();

        // Every state reached from the states in starts along the edges, each once.
        Func<IReadOnlyList<IReadOnlyList<int>>, IEnumerable<int>, IReadOnlySet<int>> walk = (edges, starts) =>
        {
            var reached = new HashSet<int>();
            var waiting = new Queue<int>(starts);

            while (waiting.TryDequeue(out var at))
            {
                if (!reached.Add(at))
                    continue;

                foreach (var next in edges[at])
                    waiting.Enqueue(next);
            }

            return reached;
        };

        var reachable = walk(moves, states.Count == 0 ? [] : [0]);
        var unreached = states.Select((state, at) => reachable.Contains(at) ? null : $"State '{state.Name}' can't be reached: Next never leads to it from the first state, and no handler in a state the reader can reach goes to it or to a state it sits in. {(state.Spec.Id is { } id ? $"Give a handler a go to '{id}'" : "Give it an id and a handler a go to it")}, or take the state away.").OfType<string>();

        var stuck = states.Select((state, at) =>
        {
            var clickable = state.Framing.Camera?.FirstOrDefault() ?? board.Components.FirstOrDefault()?.Id ?? "a component id";

            return state.Spec.Wait != true || heard[at].Any(each => each.Handler.Go is not null && kind(each.Handler) != typeof(Next)) ? null : $"State '{state.Name}' waits, so Next does nothing there, but no handler in it, in a state it sits in or on the board goes anywhere on anything but next, so the reader is stuck. Give it a handler with a go, such as {{ \"event\": \"clicked\", \"from\": \"{clickable}\", \"go\": \"next\" }}, or take wait away.";
        }).OfType<string>();

        // A loop is a group of states the board goes round by itself, each reaching the others; the reader has something
        // to do in one when a handler there listens for a click or an app's event.
        var reaches = drifts.Select(edges => walk(drifts, edges)).ToList();
        Func<int, bool> asks = at => heard[at].Any(each => kind(each.Handler) is { } raised && raised != typeof(Next) && raised != typeof(Entered) && raised != typeof(Done));
        var loops = Enumerable.Range(0, states.Count)
            .Where(at => reaches[at].Contains(at))
            .Select(at => (IReadOnlyList<int>)[.. Enumerable.Range(0, states.Count).Where(other => reaches[at].Contains(other) && reaches[other].Contains(at))])
            .DistinctBy(loop => string.Join(",", loop))
            .Where(loop => !loop.Any(asks))
            .Select(loop => loop.Count == 1
                ? $"State '{states[loop[0]].Name}' moves on by itself and comes back to itself, by a hold or a handler for entered, with nothing for the reader to click or answer, so the board goes round forever. Give it wait and a handler the reader can fire, or take a hold or a go away so the loop ends."
                : $"States {names(loop.Select(at => states[at].Name))} move on by themselves in a loop, by a hold or a handler for entered, and none of them has anything for the reader to click or answer, so the board goes round them forever. Give one of them wait and a handler the reader can fire, or take a hold or a go away so the loop ends.");

        // Two handlers with a go can fit one event when they listen for the same event, from the same place, from a
        // component and a part of it, which an event from the part fits both, or from anywhere, with the same match or
        // none; only the nearer one moves the board.
        Func<HandlerSpec, HandlerSpec, bool> clash = (first, second) => first.Event == second.Event
            && (first.From is null || second.From is null || first.From == second.From || Anchor.OnComponent.Parse(first.From).Id == second.From || Anchor.OnComponent.Parse(second.From).Id == first.From)
            && (first.Match is null || second.Match is null || Equals(first.Match, second.Match));
        var rivals = heard
            .SelectMany(each =>
            {
                var going = each.Where(handler => handler.Handler.Go is not null).ToList();

                return going.SelectMany((first, i) => going.Skip(i + 1).Where(second => clash(first.Handler, second.Handler)).Select(second => (First: first, Second: second)));
            })
            .DistinctBy(pair => (pair.First.Path, pair.Second.Path))
            .Select(pair => $"The handlers at {pair.First.Path} and {pair.Second.Path} both go somewhere when {pair.First.Handler.Event}{((pair.First.Handler.From ?? pair.Second.Handler.From) is { } from ? $" from '{from}'" : "")} comes, and only the one at {pair.First.Path} moves the board, since it is nearer or written first. Give one of them a from or a match the other doesn't fit, or take one go away.");

        // A done from an action whose view doesn't say when it finishes comes as soon as the action starts, which a chain
        // only gets away with when it waits on its own.
        var actions = StateTree.Actions(board).Where(each => each.Action.Id is not null).DistinctBy(each => each.Action.Id).ToDictionary(each => each.Action.Id!, each => each.Action, StringComparer.Ordinal);
        var hurried = StateTree.Handlers(board)
            .Where(each => kind(each.Handler) == typeof(Done) && ((each.Handler.Go is not null && each.Handler.After is null) || (each.Handler.Do ?? []).Any(action => action.After is null)))
            .Select(each => (each.Handler, each.Path, Registration: each.Handler.From is { } from && actions.TryGetValue(from, out var action) ? _stepActions.Find(action) : null))
            .Where(each => each.Registration is { ReportsDone: false })
            .Select(each => $"The handler at {each.Path} waits for done from '{each.Handler.From}', but a {each.Registration!.Name} doesn't say when it finishes, so done comes as soon as it starts and the chain won't wait for it. Give what follows an after as long as the {each.Registration.Name} takes: the handler's own after for its go, and an after on each action in its do.");

        return [.. overlaps, .. outside, .. through, .. labels, .. untitled, .. uncamera, .. unreached, .. stuck, .. loops, .. rivals, .. hurried];
    }
}
