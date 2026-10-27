using FluentValidation;
using FluentValidation.Results;

namespace AstraVisual;

/// <summary>
/// Checks a board that was read fine against the rules the core knows on its own: component ids are unique, cameras and
/// the fields an app marked as references point at components on the board, every effect a step applies is registered
/// and lands on a component that reacts to it, on any component when the board carries it out, or on any line when the
/// canvas carries it out on lines, nothing moves a line, a line's flow has a speed the canvas can play and its retarget
/// points at an anchor it can reach, a part anchor such as <c>"cell#nucleus"</c> names a part its component has when
/// the component's type says which parts it has, an effect passes its own check against the component it lands on, a
/// camera rectangle has a size, a canvas has a size, and a step's hold and its actions' after and keep are ones the
/// board can play, and an action's side is on one whose view is anchored on a component. Failures are at the same paths
/// as reading problems, such as <c>components[4].id</c>.
/// </summary>
public sealed class BoardValidator : AbstractValidator<BoardSpec>
{
    private readonly ComponentCatalog _components;
    private readonly StepActionCatalog _stepActions;
    private readonly EffectCatalog _effects;

    /// <summary>
    /// Builds the board rules, with the catalogs that know which fields of each piece hold component ids, which effects
    /// step actions apply, and which components react to them.
    /// </summary>
    public BoardValidator(ComponentCatalog components, StepActionCatalog stepActions, EffectCatalog effects)
    {
        _components = components;
        _stepActions = stepActions;
        _effects = effects;

        RuleFor(board => board.Canvas!.Width)
            .GreaterThan(0)
            .WithMessage("A canvas needs a width above 0.")
            .OverridePropertyName("canvas.width")
            .When(board => board.Canvas is not null);

        RuleFor(board => board.Canvas!.Height)
            .GreaterThan(0)
            .WithMessage("A canvas needs a height above 0.")
            .OverridePropertyName("canvas.height")
            .When(board => board.Canvas is not null);

        RuleFor(board => board).Custom(CheckIds);
        RuleFor(board => board).Custom(CheckTimeline);
        RuleFor(board => board).Custom(CheckSides);
    }

    /// <summary>
    /// Adds a failure for each step whose hold is outside 500 to 600000 milliseconds, each action whose after is outside 0
    /// to 10000 milliseconds, and each kept action that shows a view, since a view shows during its own step alone.
    /// </summary>
    private void CheckTimeline(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        for (var i = 0; i < (board.Steps?.Count ?? 0); i++)
        {
            var step = board.Steps![i];
            var actions = step.Actions ?? [];

            if (step.Hold is { } hold && (hold < 500 || hold > 600000))
                context.AddFailure(new ValidationFailure($"steps[{i}].hold", $"A step's hold is how long it plays before the board moves on, in milliseconds from 500 to 600000, not {hold}. Give one in that range, or leave it out to wait for the person."));

            for (var j = 0; j < actions.Count; j++)
            {
                var registration = _stepActions.Find(actions[j]);

                if (actions[j].After is { } after && (after < 0 || after > 10000))
                    context.AddFailure(new ValidationFailure($"steps[{i}].actions[{j}].after", $"An action's after is how long its step plays before it starts, in milliseconds from 0 to 10000, not {after}. Give one in that range, or leave it out to start with the step."));

                if (actions[j].Keep == true && registration?.View is not null)
                    context.AddFailure(new ValidationFailure($"steps[{i}].actions[{j}].keep", $"A {registration.Name} shows a view, which only shows during its own step, so it can't be kept. Take keep away, and repeat the {registration.Name} in each step that should show it."));
            }
        }
    }

    /// <summary>
    /// Adds a failure for each action with a side that shows no view, or whose view is placed at a point on the board
    /// rather than beside a component, since a side only says where a view goes around the component it is anchored on.
    /// </summary>
    private void CheckSides(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        for (var i = 0; i < (board.Steps?.Count ?? 0); i++)
        {
            var actions = board.Steps![i].Actions ?? [];

            for (var j = 0; j < actions.Count; j++)
            {
                var registration = _stepActions.Find(actions[j]);
                var place = registration?.FindPlace(actions[j]);

                if (actions[j].ViewSide is null || registration is null)
                    continue;

                if (registration.View is null || place is null)
                    context.AddFailure(new ValidationFailure($"steps[{i}].actions[{j}].side", $"A {registration.Name} shows no view beside a component, so it has no side. Take side away."));

                if (place?.At is Anchor.AtPoint)
                    context.AddFailure(new ValidationFailure($"steps[{i}].actions[{j}].side", $"This {registration.Name} is placed at a point on the board, where its view sits with its top left corner on the point, so side does nothing. Anchor it on a component, or take side away."));
            }
        }
    }

    /// <summary>
    /// Adds a failure for each repeated component id or one with a <c>#</c>, which marks a part, for each camera id or
    /// reference in a component or step action that is not on the board, for each part anchor to a part its component
    /// doesn't have, for each camera rectangle without a width and height above 0, for each effect that fails its own
    /// check against the component it lands on, for each effect a step applies that isn't registered or lands on a
    /// component that doesn't react to it, for each <see cref="MoveTo"/> on a line, which has no place of its own to
    /// move, for each <see cref="Flowing"/> whose speed is outside 10 to 1000, and for each <see cref="Retarget"/> to a
    /// component that isn't on the board, to the line itself, or to the component the line starts on.
    /// </summary>
    private void CheckIds(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        var components = new Dictionary<string, ComponentSpec>(StringComparer.Ordinal);

        for (var i = 0; i < board.Components.Count; i++)
        {
            var id = board.Components[i].Id;

            if (!components.TryAdd(id, board.Components[i]))
                context.AddFailure(new ValidationFailure($"components[{i}].id", $"There is already a component '{id}'. Each component needs its own id."));

            if (id.Contains('#'))
                context.AddFailure(new ValidationFailure($"components[{i}].id", $"The id '{id}' has a #, which marks a part of a component, such as \"cell#nucleus\". Give it an id without one."));
        }

        // What is wrong with naming this part of the component id: one its type says it doesn't have, or one that can't
        // be a part at all. A missing component is reported on its own.
        Func<string, string?, string?> partProblem = (id, part) =>
        {
            if (part is null || !components.TryGetValue(id, out var component))
                return null;

            var registration = _components.Find(component);
            var parts = registration?.FindParts(component);
            var position = new Anchor.OnComponent(id, part).Position;
            var listed = parts is null ? "" : parts.Count == 0 ? $" A {registration!.Name} like '{id}' has no parts." : $" Its parts are: {string.Join(", ", parts.Select((name, i) => $"{i + 1} {name}"))}. Write one as \"{id}#{parts[0]}\" or \"{id}#1\".";

            if (part.Length == 0)
                return $"A part anchor needs a part after the #, a name or a position counting from 1, such as \"{id}#1\".{listed}";

            if (position is 0)
                return $"Part positions count from 1, so '{id}#0' names no part.{listed}";

            if (parts is not null && position is { } at && at > parts.Count)
                return $"'{id}' has {parts.Count} {(parts.Count == 1 ? "part" : "parts")}, so it has no part {at}.{listed}";

            if (parts is not null && position is null && !parts.Contains(part, StringComparer.Ordinal))
                return $"'{id}' has no part '{part}'.{listed}";

            return null;
        };

        for (var i = 0; i < board.Components.Count; i++)
        {
            foreach (var reference in _components.FindReferences(board.Components[i], $"components[{i}]"))
            {
                if (!components.ContainsKey(reference.Id))
                    context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));

                if (partProblem(reference.Id, reference.Part) is { } problem)
                    context.AddFailure(new ValidationFailure(reference.Path, problem));
            }
        }

        for (var i = 0; i < (board.Steps?.Count ?? 0); i++)
        {
            var camera = board.Steps![i].Camera ?? [];
            var areas = board.Steps[i].CameraAreas ?? [];
            var actions = board.Steps[i].Actions ?? [];

            for (var j = 0; j < camera.Count; j++)
            {
                var framed = Anchor.OnComponent.Parse(camera[j]);

                if (!components.ContainsKey(framed.Id))
                    context.AddFailure(new ValidationFailure($"steps[{i}].camera[{j}]", $"There is no component '{framed.Id}' on the board."));

                if (partProblem(framed.Id, framed.Part) is { } problem)
                    context.AddFailure(new ValidationFailure($"steps[{i}].camera[{j}]", problem));
            }

            // Rectangles come after the ids, the way the board writes the camera back. Reading already refuses one read
            // from JSON at its own place, so this only catches a board built in code.
            foreach (var (area, j) in areas.Select((area, j) => (area, j)).Where(each => !(each.area.Width > 0 && each.area.Height > 0)))
                context.AddFailure(new ValidationFailure($"steps[{i}].camera[{camera.Count + j}]", $"A camera rectangle needs a width and a height above 0, in board units, not {area.Width} by {area.Height}."));

            for (var j = 0; j < actions.Count; j++)
            {
                var references = _stepActions.FindReferences(actions[j], $"steps[{i}].actions[{j}]");
                var referenced = references.Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);

                foreach (var reference in references)
                {
                    if (!components.ContainsKey(reference.Id))
                        context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));

                    if (partProblem(reference.Id, reference.Part) is { } problem)
                        context.AddFailure(new ValidationFailure(reference.Path, problem));
                }

                foreach (var applied in _stepActions.FindEffects(actions[j], $"steps[{i}].actions[{j}]"))
                {
                    var effect = _effects.Find(applied.Effect);
                    var name = applied.Effect.GetType().Name;
                    var found = components.TryGetValue(applied.Id, out var component);
                    var registration = found ? _components.Find(component!) : null;
                    var line = found ? registration?.FindLine(component!) : null;
                    var supported = effect?.ByBoard == true || (effect?.OnLines == true && registration?.IsLine == true) || (registration?.View is { } view && effect?.IsSupportedBy(view) == true);
                    var supporting = effect is null ? [] : _components.Supporting(effect).Select(supporter => supporter.Name).ToList();
                    var others = supporting.Count > 0 ? $"Components that can: {string.Join(", ", supporting)}." : "No component can yet.";

                    // A missing id the action also marked as a reference was already reported above.
                    if (!found && !referenced.Contains(applied.Path))
                        context.AddFailure(new ValidationFailure(applied.Path, $"There is no component '{applied.Id}' on the board."));

                    if (found && effect is null)
                        context.AddFailure(new ValidationFailure(applied.Path, $"{name} isn't a registered effect. Register it with AddEffect<{name}>()."));

                    if (found && effect is not null && !supported)
                        context.AddFailure(new ValidationFailure(applied.Path, $"A {registration?.Name ?? "component"} can't react to {name}. {others}"));

                    if (found && supported && registration is not null && effect!.Check(applied.Effect, new EffectTarget(component!, registration.Name, registration.FindParts(component!))) is { } refused)
                        context.AddFailure(new ValidationFailure(applied.Path, refused));

                    if (applied.Effect is Retarget { To: Anchor.OnComponent { Id: var aimed, Part: var aimedPart } } && partProblem(aimed, aimedPart) is { } partRefused)
                        context.AddFailure(new ValidationFailure(applied.Path, partRefused));

                    if (applied.Effect is MoveTo && line is not null)
                        context.AddFailure(new ValidationFailure(applied.Path, $"'{applied.Id}' is a {registration!.Name}, which runs between its ends and has no place of its own, so it can't be moved. Move the components it is anchored on instead."));

                    if (applied.Effect is Flowing { Speed: var speed } && (double.IsNaN(speed) || speed < Flowing.LeastSpeed || speed > Flowing.MostSpeed))
                        context.AddFailure(new ValidationFailure(applied.Path, $"A flow's speed is how fast its dots travel along '{applied.Id}', in board units per second from {Flowing.LeastSpeed} to {Flowing.MostSpeed}, not {speed}. Give one in that range, or leave it out for {Flowing.DefaultSpeed}."));

                    if (applied.Effect is Retarget { To: Anchor.OnComponent { Id: var target } } && !components.ContainsKey(target))
                        context.AddFailure(new ValidationFailure(applied.Path, $"'{applied.Id}' is retargeted to '{target}', but there is no component '{target}' on the board. Retarget it to a component on the board or to a place."));

                    if (applied.Effect is Retarget { To: Anchor.OnComponent { Id: var itself } } && itself == applied.Id)
                        context.AddFailure(new ValidationFailure(applied.Path, $"'{applied.Id}' is retargeted to itself, and a line can't end on itself. Retarget it to another component or to a place."));

                    if (applied.Effect is Retarget { To: Anchor.OnComponent { Id: var start, Part: var startPart } } && line?.From is Anchor.OnComponent { Id: var own, Part: var ownPart } && start == own && startPart == ownPart)
                        context.AddFailure(new ValidationFailure(applied.Path, $"'{applied.Id}' starts on '{own}', so retargeting its end to '{own}' too leaves no line to draw. Retarget it to another component or to a place."));
                }
            }
        }
    }
}
