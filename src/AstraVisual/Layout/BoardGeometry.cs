namespace AstraVisual;

/// <summary>
/// Works out where each component of a board sits, the same way the board draws it, and finds free room on a board for
/// something new. It reads each piece through the registration it was read with, so it knows every app's pieces without
/// naming any.
/// </summary>
/// <remarks>Builds the geometry, which reads components with <paramref name="components"/>.</remarks>
public sealed class BoardGeometry(ComponentCatalog components)
{
    /// <summary>The gap, in board units, the board leaves around a box it lays out itself and around everything on a board that has no canvas.</summary>
    public const double Margin = 40;
    // How far a stroke's box reaches past its points, so a person can grab it.
    private const double StrokePadding = 6;
    // How far apart the points a line counts as are, when finding the side with the most room for a view.
    private const double LineSample = 10;

    private readonly ComponentCatalog _components = components;

    /// <summary>
    /// Where each component of <paramref name="board"/> sits and how big the canvas is. A box is placed at its
    /// <c>at</c> and sized by its size or its type's default size, and a box without <c>at</c> where the board lays it
    /// out, in a row along the top. A stroke takes the box around its points, padded by 6. A line takes the box around
    /// the middles of the components it joins, or its ends at a place, and its bend or every point of its curve, with
    /// those points as its path, and its label is centred on its bend, on the middle point of its curve, or on its
    /// middle. Boxes and strokes come first, in the board's order, then lines. A component the board doesn't draw is
    /// left out, and the canvas is the board's own or, without one, the size that fits everything with a margin of 40.
    /// </summary>
    public BoardLayout Measure(BoardSpec board)
    {
        return Measure(board, []);
    }

    /// <summary>
    /// Where each component of <paramref name="board"/> sits while <paramref name="effects"/> are on, such as the
    /// effects <see cref="StepActionCatalog.FindEffects(BoardSpec, string, int)"/> finds for a state, and how big the
    /// canvas is. It measures the way <see cref="Measure(BoardSpec)"/> does, except that a component under <see
    /// cref="Hidden"/> is left out, and so is a line anchored on one, a box or stroke under <see cref="MoveTo"/> sits
    /// with its top left at the place it moves to, with the lines anchored on it following, and a line under <see
    /// cref="Retarget"/> ends at its new anchor. A hidden box still takes its turn in the row the board lays out, and a
    /// canvas the board doesn't give fits every box and stroke at its own place, hidden or not, and at the place it
    /// moves to, so the board keeps its size from state to state.
    /// </summary>
    public BoardLayout Measure(BoardSpec board, IReadOnlyList<AppliedEffect> effects)
    {
        var hidden = effects.Where(applied => applied.Effect is Hidden { Hides: true }).Select(applied => applied.Id).ToHashSet(StringComparer.Ordinal);
        var moves = effects.Where(applied => applied.Effect is MoveTo).GroupBy(applied => applied.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => ((MoveTo)group.Last().Effect).To, StringComparer.Ordinal);
        var retargets = effects.Where(applied => applied.Effect is Retarget).GroupBy(applied => applied.Id, StringComparer.Ordinal).ToDictionary(group => group.Key, group => ((Retarget)group.Last().Effect).To, StringComparer.Ordinal);
        var extents = new List<Box>();
        var areas = new Dictionary<string, Box>(StringComparer.Ordinal);
        var placed = new List<PlacedComponent>();
        var lines = new List<(string Id, Line Line, Size? Label)>();
        var next = Margin;

        foreach (var component in board.Components)
        {
            var registration = _components.Find(component);
            var line = registration?.FindLine(component);
            var points = registration?.FindStroke(component);

            // Lines are placed once every box is, since they run between the boxes.
            if (registration is not null && line is not null && !hidden.Contains(component.Id))
                lines.Add((component.Id, line, registration.View is null ? null : registration.DefaultSize));

            if (points is { Count: > 0 })
            {
                var left = points.Min(point => point.X) - StrokePadding;
                var top = points.Min(point => point.Y) - StrokePadding;
                var own = new Box(left, top, points.Max(point => point.X) + StrokePadding - left, points.Max(point => point.Y) + StrokePadding - top);
                // A moved stroke keeps its shape, with the top left of its points at the place it moves to.
                var stroke = moves.GetValueOrDefault(component.Id) is { } to ? own with { X = to.X - StrokePadding, Y = to.Y - StrokePadding } : own;

                extents.AddRange([own, stroke]);

                if (hidden.Contains(component.Id))
                    continue;

                areas[component.Id] = stroke;
                placed.Add(new PlacedComponent(component.Id, PlacedKind.Stroke, stroke));
            }

            if (line is not null || points is not null || registration?.View is null || (component.Size ?? registration.DefaultSize) is not { } size)
                continue;

            var spot = component.At ?? new Point(next, Margin);
            var at = moves.GetValueOrDefault(component.Id) ?? spot;
            var box = new Box(at.X, at.Y, size.Width, size.Height);

            next = component.At is null ? next + size.Width + Margin : next;
            extents.AddRange([box with { X = spot.X, Y = spot.Y }, box]);

            if (hidden.Contains(component.Id))
                continue;

            areas[component.Id] = box;
            placed.Add(new PlacedComponent(component.Id, PlacedKind.Box, box));
        }

        // An end on a component starts from that component's middle; an end at a place is used as it is. An end on a
        // component that isn't placed can't be drawn, and neither can its line.
        Func<Anchor, Point?> middleOf = anchor => anchor switch
        {
            Anchor.AtPoint { Point: var point } => point,
            Anchor.OnComponent { Id: var id } when areas.TryGetValue(id, out var box) => new Point(box.X + box.Width / 2, box.Y + box.Height / 2),
            _ => null,
        };

        foreach (var (id, line, label) in lines)
        {
            if (middleOf(line.From) is not { } start || middleOf(retargets.GetValueOrDefault(id) ?? line.To) is not { } end)
                continue;

            var bends = line.Bends;
            IReadOnlyList<Point> path = [start, .. bends, end];
            var drawn = new Box(path.Min(point => point.X), path.Min(point => point.Y), path.Max(point => point.X) - path.Min(point => point.X), path.Max(point => point.Y) - path.Min(point => point.Y));
            var middle = bends.Count > 0 ? bends[(bends.Count - 1) / 2] : new Point((start.X + end.X) / 2, (start.Y + end.Y) / 2);
            var words = label is null ? null : new Box(middle.X - label.Width / 2, middle.Y - label.Height / 2, label.Width, label.Height);

            areas[id] = drawn;
            placed.Add(new PlacedComponent(id, PlacedKind.Line, drawn, words, path));
        }

        var right = placed.Select(each => each.Box).Concat(extents).Select(box => box.X + box.Width).Append(0).Max();
        var bottom = placed.Select(each => each.Box).Concat(extents).Select(box => box.Y + box.Height).Append(0).Max();

        return new BoardLayout(board.Canvas ?? new Size(right + Margin, bottom + Margin), placed);
    }

    /// <summary>
    /// The top left corner of a free place for a box of <paramref name="size"/> on the board <paramref name="layout"/>
    /// measures, in whole board units: one that overlaps no component, line, line label or stroke and keeps 40 units clear
    /// of each, and of the canvas edge. Without <paramref name="near"/> it is the free place nearest the top left, row by
    /// row; with the id of a placed component, the free place whose middle is closest to that component's middle. When no
    /// free place fits inside the canvas, the box goes just right of or below everything, whichever grows the canvas less,
    /// or with <paramref name="near"/>, whichever is closer to it.
    /// </summary>
    public FreeSpace FindSpace(BoardLayout layout, Size size, string? near = null)
    {
        IReadOnlyList<Box> taken = [.. layout.Components.Select(each => each.Box), .. layout.Components.Select(each => each.Label).OfType<Box>()];
        var target = layout.Components.FirstOrDefault(each => each.Id == near)?.Box;
        var canvas = layout.Canvas;
        var right = taken.Select(box => box.X + box.Width).Append(0).Max();
        var bottom = taken.Select(box => box.Y + box.Height).Append(0).Max();
        var aimX = target is null ? 0 : target.X + target.Width / 2;
        var aimY = target is null ? 0 : target.Y + target.Height / 2;
        // A free place nearest the top left touches the margin or the gap past something, on each side, and one near a
        // component may also sit before something, or line up with that component.
        IReadOnlyList<double> xs =
        [
            Margin,
            Math.Floor(canvas.Width - Margin - size.Width),
            .. taken.Select(box => Math.Ceiling(box.X + box.Width + Margin)),
            .. taken.Select(box => Math.Floor(box.X - Margin - size.Width)),
            .. target is null ? Array.Empty<double>() : [Math.Round(target.X), Math.Round(aimX - size.Width / 2)],
        ];
        IReadOnlyList<double> ys =
        [
            Margin,
            Math.Floor(canvas.Height - Margin - size.Height),
            .. taken.Select(box => Math.Ceiling(box.Y + box.Height + Margin)),
            .. taken.Select(box => Math.Floor(box.Y - Margin - size.Height)),
            .. target is null ? Array.Empty<double>() : [Math.Round(target.Y), Math.Round(aimY - size.Height / 2)],
        ];
        Func<Point, bool> inside = at => at.X >= Margin && at.Y >= Margin && at.X + size.Width <= canvas.Width - Margin && at.Y + size.Height <= canvas.Height - Margin;
        Func<Point, bool> clear = at => taken.All(box => at.X >= box.X + box.Width + Margin || at.X + size.Width + Margin <= box.X || at.Y >= box.Y + box.Height + Margin || at.Y + size.Height + Margin <= box.Y);
        Func<Point, double> distance = at => Math.Pow(at.X + size.Width / 2 - aimX, 2) + Math.Pow(at.Y + size.Height / 2 - aimY, 2);
        Func<Point, double> grown = at => Math.Max(canvas.Width, at.X + size.Width + Margin) * Math.Max(canvas.Height, at.Y + size.Height + Margin);
        var free = xs.Distinct().SelectMany(x => ys.Distinct().Select(y => new Point(x, y))).Where(inside).Where(clear);
        var found = target is null ? free.OrderBy(at => at.Y).ThenBy(at => at.X).FirstOrDefault() : free.OrderBy(distance).ThenBy(at => at.Y).ThenBy(at => at.X).FirstOrDefault();

        if (found is not null)
            return new FreeSpace(found, true);

        var beside = new Point(Math.Ceiling(right + Margin), Math.Max(Margin, Math.Round(target?.Y ?? Margin)));
        var under = new Point(Math.Max(Margin, Math.Round(target?.X ?? Margin)), Math.Ceiling(bottom + Margin));
        var cost = target is null ? grown : distance;

        return new FreeSpace(cost(beside) <= cost(under) ? beside : under, false);
    }

    /// <summary>
    /// The side of <paramref name="anchor"/> where a step action's view of <paramref name="size"/> leaves the most free
    /// room once it is in, on the board <paramref name="layout"/> measures, which is how the board resolves
    /// <see cref="Side.Auto"/>. For each side it looks along the strip the view would take, as wide or as tall as the
    /// view and lined up the way the board places it, and measures from the anchor's edge to the nearest box, stroke,
    /// line label or point of a line in that strip, or to the canvas edge, then takes away the view's own width or
    /// height. The component <paramref name="anchorId"/> doesn't count against itself, and <paramref name="views"/>,
    /// such as views already placed in the same state, count like components. On a tie it keeps
    /// <paramref name="preferred"/>, then right, below, left and above, in that order.
    /// </summary>
    public Side FindSide(BoardLayout layout, Box anchor, Size size, Side preferred = Side.Right, string? anchorId = null, IReadOnlyList<Box>? views = null)
    {
        // A line takes room all along its path, so it counts as points every few units along each stretch of it.
        Func<Point, Point, IEnumerable<Box>> along = (from, to) =>
        {
            var count = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(Math.Pow(to.X - from.X, 2) + Math.Pow(to.Y - from.Y, 2)) / LineSample));

            return Enumerable.Range(0, count + 1).Select(i => new Box(from.X + (to.X - from.X) * i / count, from.Y + (to.Y - from.Y) * i / count, 0, 0));
        };
        IReadOnlyList<Box> taken =
        [
            .. layout.Components.Where(each => each.Id != anchorId && each.Kind != PlacedKind.Line).Select(each => each.Box),
            .. layout.Components.Select(each => each.Label).OfType<Box>(),
            .. layout.Components.Where(each => each.Path is { Count: > 1 }).SelectMany(each => each.Path!.Zip(each.Path!.Skip(1)).SelectMany(stretch => along(stretch.First, stretch.Second))),
            .. views ?? [],
        ];
        var canvas = layout.Canvas;
        var right = anchor.X + anchor.Width;
        var bottom = anchor.Y + anchor.Height;
        Func<Box, bool> beside = box => box.Y < anchor.Y + size.Height && box.Y + box.Height > anchor.Y;
        Func<Box, bool> overOrUnder = box => box.X < anchor.X + size.Width && box.X + box.Width > anchor.X;
        Func<Side, double> room = side => side switch
        {
            Side.Right => taken.Where(box => beside(box) && box.X + box.Width > right).Select(box => box.X - right).Append(canvas.Width - right).Min() - size.Width,
            Side.Left => taken.Where(box => beside(box) && box.X < anchor.X).Select(box => anchor.X - box.X - box.Width).Append(anchor.X).Min() - size.Width,
            Side.Above => taken.Where(box => overOrUnder(box) && box.Y < anchor.Y).Select(box => anchor.Y - box.Y - box.Height).Append(anchor.Y).Min() - size.Height,
            _ => taken.Where(box => overOrUnder(box) && box.Y + box.Height > bottom).Select(box => box.Y - bottom).Append(canvas.Height - bottom).Min() - size.Height,
        };
        IReadOnlyList<Side> order = [preferred == Side.Auto ? Side.Right : preferred, Side.Right, Side.Below, Side.Left, Side.Above];

        return order.Distinct().OrderByDescending(room).First();
    }
}

/// <summary>Where everything on a board sits, the way the board draws it.</summary>
/// <param name="Canvas">How big the board is: its own canvas, or the size that fits everything with a margin.</param>
/// <param name="Components">Each component the board draws, with its box.</param>
public sealed record BoardLayout(Size Canvas, IReadOnlyList<PlacedComponent> Components);

/// <summary>One component the board draws and the box it takes up.</summary>
/// <param name="Id">The component's id.</param>
/// <param name="Kind">Whether it is a box, a line or a stroke.</param>
/// <param name="Box">The box it takes up: a box's own, the box around a line's ends and bend, or a stroke's points.</param>
/// <param name="Label">The box of a line's label, centred on its bend or its middle, or null when it has none.</param>
/// <param name="Path">
/// The points a line runs through, in order: the middle of the component it starts on or its place, its bend or the
/// points of its curve if it has them, and the middle of the component it ends on or its place. Null for a box or a
/// stroke.
/// </param>
public sealed record PlacedComponent(string Id, PlacedKind Kind, Box Box, Box? Label = null, IReadOnlyList<Point>? Path = null);

/// <summary>A free place for a new box on a board.</summary>
/// <param name="At">The box's top left corner, ready to use as its <c>at</c>.</param>
/// <param name="InCanvas">Whether the box fits inside the canvas there, or had to go past everything.</param>
public sealed record FreeSpace(Point At, bool InCanvas);
