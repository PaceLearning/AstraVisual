using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;

namespace AstraVisual;

/// <summary>
/// One type of component an app has registered, found from JSON by its <see cref="Name"/>.
/// </summary>
public abstract record ComponentRegistration
{
    /// <summary>The component's name in JSON, the word after <c>"type"</c>, such as <c>"card"</c>.</summary>
    public required string Name { get; init; }

    /// <summary>The record the component's JSON is read into.</summary>
    public abstract Type Spec { get; }

    /// <summary>
    /// The <see cref="ComponentView{TSpec}"/> that draws the component's words; without one, the component is checked but
    /// not drawn. The annotation keeps the whole view when the app is trimmed, which is what Blazor asks of any component
    /// it builds from a type.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    public Type? View { get; init; }

    /// <summary>The size the component takes on the board when it gives none.</summary>
    public Size? DefaultSize { get; init; }

    /// <summary>The shape the board sketches under the component's view.</summary>
    public Outline Outline { get; init; } = Outline.Rectangle;

    /// <summary>
    /// The events the component's view raises, such as an app's answered event from a quiz, so the guide can list them
    /// under the component and the board check can refuse a handler that listens to the component for an event it never
    /// raises.
    /// </summary>
    public IReadOnlyList<Type> Raises { get; init; } = [];

    /// <summary>
    /// Whether the component's view tells the board when an effect it plays has finished, such as when a shake's animation
    /// ends, so the board raises <see cref="Done"/> for the action that applied it then; without it, the board raises
    /// <see cref="Done"/> as soon as the action starts, so a chain of actions never hangs.
    /// </summary>
    public bool ReportsDone { get; init; }

    /// <summary>
    /// The SVG path the board sketches as <paramref name="spec"/>'s outline when its type's outline is
    /// <see cref="Outline.Path"/>, in a square 100 units wide and 100 tall stretched to the component's size, or null when
    /// it has none.
    /// </summary>
    public virtual string? FindOutlinePath(ComponentSpec spec)
    {
        return null;
    }

    /// <summary>Reads <paramref name="json"/> into this type's record, or gives back what is wrong at <paramref name="path"/>.</summary>
    public abstract ReadResult<ComponentSpec> Read(JsonElement json, string path);

    /// <summary>
    /// Writes <paramref name="spec"/> as the JSON <see cref="Read"/> reads, without its name in JSON, or null when it isn't
    /// of this registration's type.
    /// </summary>
    public abstract JsonElement? Write(ComponentSpec spec);

    /// <summary>What the AI reads about this piece: its name, what it is for, its own fields and an example.</summary>
    public abstract PieceDescription Describe();

    /// <summary>Checks <paramref name="spec"/> against this type's own rules, giving back what is wrong at <paramref name="path"/>.</summary>
    public abstract IReadOnlyList<Problem> Validate(ComponentSpec spec, string path);

    /// <summary>
    /// Every component id <paramref name="spec"/> points at, at its path inside <paramref name="path"/>: the fields it
    /// marked as references, and the ends of its line that are anchored on a component.
    /// </summary>
    public abstract IReadOnlyList<Reference> FindReferences(ComponentSpec spec, string path);

    /// <summary>The line <paramref name="spec"/> draws, or null when it is a box or one of its ends is missing.</summary>
    public abstract Line? FindLine(ComponentSpec spec);

    /// <summary>Whether a person can move the ends of this type's lines on the board.</summary>
    public abstract bool CanReanchor { get; }

    /// <summary>A copy of the line <paramref name="spec"/> with new ends and bend, or null when it isn't a line that can be changed.</summary>
    public abstract ComponentSpec? Reanchor(ComponentSpec spec, Anchor from, Anchor to, Point? via);

    /// <summary>Whether this type of component is drawn as a line between two anchors, so effects on lines land on it.</summary>
    public virtual bool IsLine => false;

    /// <summary>Whether a person can move the points this type's curved lines run through on the board.</summary>
    public virtual bool CanRecurve => false;

    /// <summary>
    /// A copy of the line <paramref name="spec"/> curving through new <paramref name="points"/>, or null when it isn't a
    /// line whose curve can be changed.
    /// </summary>
    public virtual ComponentSpec? Recurve(ComponentSpec spec, IReadOnlyList<Point> points)
    {
        return null;
    }

    /// <summary>
    /// Whether this type of component says which parts it has, so the board check can refuse a part anchor, such as
    /// <c>"search#9"</c>, to a part it doesn't have.
    /// </summary>
    public virtual bool HasParts => false;

    /// <summary>
    /// The names of the parts <paramref name="spec"/> has, in order, so a position counting from 1 picks the name at that
    /// place in the list, or null when its type doesn't say which parts it has.
    /// </summary>
    public virtual IReadOnlyList<string>? FindParts(ComponentSpec spec)
    {
        return null;
    }

    /// <summary>The points of the stroke <paramref name="spec"/> draws, or null when it isn't a stroke.</summary>
    public abstract IReadOnlyList<StrokePoint>? FindStroke(ComponentSpec spec);

    /// <summary>A copy of the stroke <paramref name="spec"/> through new points, or null when it isn't a stroke that can be moved.</summary>
    public abstract ComponentSpec? Repoint(ComponentSpec spec, IReadOnlyList<StrokePoint> points);

    /// <summary>
    /// <paramref name="spec"/> without the deleted components in <paramref name="ids"/>: the spec itself when it doesn't
    /// point at them, a copy with them taken out of its lists, or null when it has to be deleted too, such as a line with
    /// an end on one of them.
    /// </summary>
    public abstract ComponentSpec? Without(ComponentSpec spec, IReadOnlySet<string> ids);
}

/// <summary>
/// The registration of one type of component, which knows the record its JSON is read into.
/// </summary>
/// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
public sealed record ComponentRegistration<TSpec> : ComponentRegistration where TSpec : ComponentSpec
{
    /// <summary>The source generated JSON information that reads and writes <typeparamref name="TSpec"/>.</summary>
    public required JsonTypeInfo<TSpec> Json { get; init; }

    /// <summary>The component's own rules, such as how long a label may be; without one, nothing beyond reading is checked.</summary>
    public IValidator<TSpec>? Validator { get; init; }

    /// <summary>The fields that hold component ids, such as an arrow's <c>from</c>; without them, the component points at nothing.</summary>
    public SpecReferences<TSpec>? References { get; init; }

    /// <summary>Makes the component a line between two anchors, such as an arrow; without it, the component is a box.</summary>
    public SpecLine<TSpec>? Line { get; init; }

    /// <summary>Makes the component a freehand stroke through a list of points, such as a pen mark.</summary>
    public SpecStroke<TSpec>? Stroke { get; init; }

    /// <summary>What the component is for and what its fields mean, for the AI; without it, only its fields' names and types are known.</summary>
    public SpecDescriptor<TSpec>? Descriptor { get; init; }

    /// <summary>
    /// Gives the names of a component's parts from its spec, in order, such as the lines of a code block or the organelles
    /// of a cell, so part anchors to parts it doesn't have are refused; without it, any part passes the check.
    /// </summary>
    public Func<TSpec, IReadOnlyList<string>>? Parts { get; init; }

    /// <summary>
    /// Gives the SVG path of the component's outline from its spec when <see cref="ComponentRegistration.Outline"/> is
    /// <see cref="Outline.Path"/>, such as <c>_ =&gt; "M 50 0 C 90 0 100 40 100 60 C 100 90 70 100 50 100 C 20 100 0 80 0 50 C 0 20 20 0 50 0 Z"</c>
    /// for a lumpy cell, or one built from the spec's own fields. It is written in a square 100 units wide and 100 tall,
    /// with 0,0 at the component's top left and 100,100 at its bottom right, and the canvas stretches it to the
    /// component's size, so a path for a circle draws an oval on a box that isn't square. Every SVG path command works,
    /// in capitals for places in the square or in lowercase for steps from the last point; the flags of an arc are written
    /// as separate numbers, and an arc that is turned is only stretched approximately. The canvas sketches it with the
    /// rough stroke of every outline, in the accent colour and thicker under <see cref="Emphasize"/>, and a line anchored
    /// on the component ends where it crosses the path, or at the component's box when the path can't be read or the line
    /// doesn't cross it. Without a path the board sketches no outline.
    /// </summary>
    public Func<TSpec, string>? OutlinePath { get; init; }

    /// <inheritdoc/>
    public override Type Spec => typeof(TSpec);

    /// <inheritdoc/>
    public override string? FindOutlinePath(ComponentSpec spec)
    {
        return spec is TSpec typed ? OutlinePath?.Invoke(typed) : null;
    }

    /// <inheritdoc/>
    public override ReadResult<ComponentSpec> Read(JsonElement json, string path)
    {
        try
        {
            return json.Deserialize(Json)!;
        }
        catch (JsonException exception)
        {
            return ReadResult<ComponentSpec>.Fail(JsonPaths.Join(path, exception.Path), exception.Message);
        }
    }

    /// <inheritdoc/>
    public override JsonElement? Write(ComponentSpec spec)
    {
        return spec is TSpec typed ? JsonSerializer.SerializeToElement(typed, Json) : null;
    }

    /// <inheritdoc/>
    public override PieceDescription Describe()
    {
        // The fields every component has are described once, by the guide.
        var fields = FieldDescription.Describe(typeof(TSpec), Json.Properties.Where(property => property.AttributeProvider is not MemberInfo { DeclaringType: var declaring } || declaring != typeof(ComponentSpec)), (shape, property) => Descriptor?.Meaning(shape, property));
        JsonElement? example = Descriptor?.ExampleSpec is { } shown ? JsonSerializer.SerializeToElement(shown, Json) : null;

        return new PieceDescription(Name, Descriptor?.Purpose, fields, example) { HasParts = Parts is not null, ExampleParts = Descriptor?.ExampleSpec is { } parted ? Parts?.Invoke(parted) : null };
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Problem> Validate(ComponentSpec spec, string path)
    {
        if (Validator is null || spec is not TSpec typed)
            return [];

        return [.. Validator.Validate(typed).Errors.Select(failure => new Problem(JsonPaths.Validation(path, failure.PropertyName), failure.ErrorMessage))];
    }

    /// <inheritdoc/>
    public override IReadOnlyList<Reference> FindReferences(ComponentSpec spec, string path)
    {
        if (spec is not TSpec typed)
            return [];

        var line = Line?.Find(typed);
        IReadOnlyList<Reference> marked = References?.Find(typed) ?? [];
        IReadOnlyList<Reference> ends =
        [
            .. line?.From is Anchor.OnComponent from ? [new Reference(line.FromPath, from.Id, from.Part)] : Array.Empty<Reference>(),
            .. line?.To is Anchor.OnComponent to ? [new Reference(line.ToPath, to.Id, to.Part)] : Array.Empty<Reference>(),
        ];

        return [.. marked.Concat(ends).Select(reference => reference with { Path = JsonPaths.Property(path, reference.Path) })];
    }

    /// <inheritdoc/>
    public override Line? FindLine(ComponentSpec spec)
    {
        return spec is TSpec typed ? Line?.Find(typed) : null;
    }

    /// <inheritdoc/>
    public override bool CanReanchor => Line?.CanReanchor ?? false;

    /// <inheritdoc/>
    public override ComponentSpec? Reanchor(ComponentSpec spec, Anchor from, Anchor to, Point? via)
    {
        return spec is TSpec typed ? Line?.Reanchor(typed, from, to, via) : null;
    }

    /// <inheritdoc/>
    public override bool IsLine => Line is not null;

    /// <inheritdoc/>
    public override bool CanRecurve => Line?.CanRecurve ?? false;

    /// <inheritdoc/>
    public override ComponentSpec? Recurve(ComponentSpec spec, IReadOnlyList<Point> points)
    {
        return spec is TSpec typed ? Line?.Recurve(typed, points) : null;
    }

    /// <inheritdoc/>
    public override bool HasParts => Parts is not null;

    /// <inheritdoc/>
    public override IReadOnlyList<string>? FindParts(ComponentSpec spec)
    {
        return spec is TSpec typed ? Parts?.Invoke(typed) : null;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<StrokePoint>? FindStroke(ComponentSpec spec)
    {
        return spec is TSpec typed ? Stroke?.Find(typed) : null;
    }

    /// <inheritdoc/>
    public override ComponentSpec? Repoint(ComponentSpec spec, IReadOnlyList<StrokePoint> points)
    {
        return spec is TSpec typed ? Stroke?.Repoint(typed, points) : null;
    }

    /// <inheritdoc/>
    public override ComponentSpec? Without(ComponentSpec spec, IReadOnlySet<string> ids)
    {
        if (spec is not TSpec typed)
            return spec;

        var line = Line?.Find(typed);

        if (new[] { line?.From, line?.To }.OfType<Anchor.OnComponent>().Any(end => ids.Contains(end.Id)))
            return null;

        return References is null ? typed : References.Without(typed, ids);
    }
}
