namespace AstraVisual;

/// <summary>
/// Copies components so they can go on a board again, such as when a person duplicates what is selected or pastes what
/// they copied: each copy gets a fresh id and moves by an offset.
/// </summary>
/// <remarks>Builds the copier from the catalog that knows how each type of component is a box, a line or a stroke.</remarks>
public sealed class BoardCopier(ComponentCatalog componentsCatalog)
{
    /// <summary>
    /// Copies of <paramref name="components"/> to go on <paramref name="board"/>, each with a fresh id named after its
    /// registration and the first number free on the board, such as <c>card-2</c>, and moved by <paramref name="offset"/>.
    /// A box moves its place and a stroke its points. A line end on a component that is copied too goes on that copy; an
    /// end on any other component stays on it, and an end at a place moves with the bend and the points of a curve. A copy that would point at a
    /// component no longer on the board loses that id, or is left out when it can't do without it, and so is a line or
    /// stroke that can't be moved, or a component with no registration. The board given is left as it is, and the copies
    /// are only given back, for the caller to add.
    /// </summary>
    public IReadOnlyList<ComponentSpec> Copy(BoardSpec board, IEnumerable<ComponentSpec> components, Point offset)
    {
        var copying = components.Select(component => (Spec: component, Registration: componentsCatalog.Find(component))).ToList();
        var taken = board.Components.Select(component => component.Id).ToHashSet(StringComparer.Ordinal);
        var renamed = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var (component, registration) in copying)
        {
            if (registration is null)
                continue;

            var number = Enumerable.Range(1, taken.Count + 1).First(n => !taken.Contains($"{registration.Name}-{n}"));

            renamed[component.Id] = $"{registration.Name}-{number}";
            taken.Add(renamed[component.Id]);
        }

        Func<Point, Point> moved = point => new Point(point.X + offset.X, point.Y + offset.Y);
        Func<Anchor, Anchor> moveEnd = anchor => anchor switch
        {
            Anchor.OnComponent { Id: var id } when renamed.TryGetValue(id, out var copy) => new Anchor.OnComponent(copy),
            Anchor.AtPoint { Point: var point } => new Anchor.AtPoint(moved(point)),
            _ => anchor,
        };

        var copies = copying
            .Where(each => each.Registration is not null)
            .Select(each =>
            {
                var registration = each.Registration!;
                var copy = each.Spec with { Id = renamed[each.Spec.Id] };
                var line = registration.FindLine(copy);
                var points = registration.FindStroke(copy);

                var reanchored = line is null ? null : registration.Reanchor(copy, moveEnd(line.From), moveEnd(line.To), line.Via is { } via ? moved(via) : null);

                // A curve's points move with the copy when its registration can change them, and stay put otherwise.
                if (line is not null)
                    return (Registration: registration, Copy: line.Curve is { } curve && reanchored is not null ? registration.Recurve(reanchored, [.. curve.Select(moved)]) ?? reanchored : reanchored);

                if (points is not null)
                    return (Registration: registration, Copy: registration.Repoint(copy, [.. points.Select(point => point with { X = point.X + offset.X, Y = point.Y + offset.Y })]));

                return (Registration: registration, Copy: (ComponentSpec?)(copy with { At = copy.At is { } at ? moved(at) : null }));
            })
            .Where(each => each.Copy is not null)
            .ToList();

        // A copy can point at a component that is gone since it was copied, such as an arrow pasted after its card was cut.
        return [.. copies
            .Select(each =>
            {
                var gone = each.Registration.FindReferences(each.Copy!, "").Select(reference => reference.Id).Where(id => !taken.Contains(id)).ToHashSet(StringComparer.Ordinal);

                return each.Registration.Without(each.Copy!, gone);
            })
            .OfType<ComponentSpec>()];
    }
}
