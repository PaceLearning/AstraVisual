using FluentValidation;
using FluentValidation.Results;

namespace AstraVisual;

/// <summary>
/// Checks a board that was read fine against the rules the core knows on its own: component ids are unique, cameras and
/// the fields an app marked as references point at components on the board, every effect an action applies is registered
/// and lands on a component that reacts to it, on any component when the board carries it out, or on any line when the
/// canvas carries it out on lines, nothing moves a line, a line's flow has a speed the canvas can play and its retarget
/// points at an anchor it can reach, a part anchor such as <c>"cell#nucleus"</c> names a part its component has when
/// the component's type says which parts it has, an effect passes its own check against the component it lands on, a
/// camera rectangle has a size, a canvas has a size, and a state's hold and every action's after and keep are ones the
/// board can play, and an action's side is on one whose view is anchored on a component. For the graph of states, state
/// ids and action ids are each unique on the board, states nest at most <see cref="StateSpec.MostDepth"/> deep, every
/// state has an id once the board uses handlers or states inside states, wait and hold sit only on states without states
/// inside them, and every
/// handler listens for a registered event, from something that exists and raises it, with a match only when its event has
/// one, a do or a go, and a go to a state that exists. It looks at the states at every depth and at the actions of every
/// handler as well as each state's own. Failures are at the same paths as reading problems, such as
/// <c>components[4].id</c>.
/// </summary>
public sealed class BoardValidator : AbstractValidator<BoardSpec>
{
    private readonly ComponentCatalog _components;
    private readonly StepActionCatalog _stepActions;
    private readonly EffectCatalog _effects;
    private readonly EventCatalog _events;

    /// <summary>
    /// Builds the board rules, with the catalogs that know which fields of each piece hold component ids, which effects
    /// step actions apply, which components react to them, and which events handlers can listen for.
    /// </summary>
    public BoardValidator(ComponentCatalog components, StepActionCatalog stepActions, EffectCatalog effects, EventCatalog events)
    {
        _components = components;
        _stepActions = stepActions;
        _effects = effects;
        _events = events;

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
        RuleFor(board => board).Custom(CheckStates);
        RuleFor(board => board).Custom(CheckHandlers);
    }

    /// <summary>
    /// Adds a failure for each state id already used by another state at any depth, each state called <c>next</c>,
    /// <c>back</c> or <c>end</c>, which a go means itself, each state nested deeper than <see cref="StateSpec.MostDepth"/>,
    /// each state without an id on a board that uses handlers or states inside states, each wait or hold on a state with
    /// states inside it, which is never current on its own, and each action id already used by another action, a state's
    /// or a handler's.
    /// </summary>
    private void CheckStates(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        var states = new HashSet<string>(StringComparer.Ordinal);
        var actions = new HashSet<string>(StringComparer.Ordinal);
        var graph = board.On is { Count: > 0 } || StateTree.States(board).Any(each => each.State.On is { Count: > 0 } || each.State.States is { Count: > 0 });

        foreach (var (state, path, depth) in StateTree.States(board))
        {
            var parent = state.States is { Count: > 0 };

            if (graph && state.Id is null)
                context.AddFailure(new ValidationFailure($"{path}.id", "This board uses handlers or states inside states, so every state needs an id, which a handler's go and from name it by. Give this one an id of its own, such as \"ask\"."));

            if (parent && state.Wait == true)
                context.AddFailure(new ValidationFailure($"{path}.wait", "A state with states inside it is never current on its own, so its wait would hold nothing. Put wait on the states inside it that should hold Next."));

            if (parent && state.Hold is not null)
                context.AddFailure(new ValidationFailure($"{path}.hold", "A state with states inside it is never current on its own, so its hold would never run out. Put a hold on the states inside it that should move on by themselves."));

            if (state.Id is { } id && !states.Add(id))
                context.AddFailure(new ValidationFailure($"{path}.id", $"There is already a state '{id}'. Each state needs its own id across every list of states on the board, since a handler's go names one."));

            if (state.Id is "next" or "back" or "end")
                context.AddFailure(new ValidationFailure($"{path}.id", $"A go of \"{state.Id}\" means something of its own, so a state called '{state.Id}' could never be gone to. Give it another id."));

            // Only the first state past the limit is reported; the states inside it come up a level with it.
            if (depth == StateSpec.MostDepth + 1)
                context.AddFailure(new ValidationFailure(path, $"States nest at most {StateSpec.MostDepth} deep, and this one is {depth} deep. Move it, with the states inside it, up a level."));
        }

        foreach (var (action, path) in StateTree.Actions(board).Where(each => each.Action.Id is not null && !actions.Add(each.Action.Id)))
            context.AddFailure(new ValidationFailure($"{path}.id", $"There is already an action '{action.Id}'. Each action needs its own id on the board, since a handler's from names one."));
    }

    /// <summary>
    /// Adds a failure for each handler that listens for an event that isn't registered, has neither a do nor a go, has a
    /// match its event has none of or of another record than its event reads, goes to a state that isn't on the board, or
    /// names in from something its event can't come from: anything for next, which the board raises itself, something
    /// other than a state for entered, a component for clicked or an action for done, and for an app's event an action or
    /// component whose registration doesn't raise it. A part named in from is checked with the other part anchors.
    /// </summary>
    private void CheckHandlers(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        var events = string.Join(", ", _events.All.Select(registration => registration.Name));
        var states = StateTree.States(board).Select(each => each.State.Id).OfType<string>().ToHashSet(StringComparer.Ordinal);
        var goes = states.Count == 0 ? "Give \"next\", \"back\" or \"end\", or give the state you mean an id and name it here." : $"Go to one of the states {string.Join(", ", states.Select(id => $"'{id}'"))}, or give \"next\", \"back\" or \"end\".";
        var components = board.Components.DistinctBy(component => component.Id).ToDictionary(component => component.Id, StringComparer.Ordinal);
        var actions = StateTree.Actions(board).Where(each => each.Action.Id is not null).DistinctBy(each => each.Action.Id).ToDictionary(each => each.Action.Id!, each => each.Action, StringComparer.Ordinal);

        foreach (var (handler, path) in StateTree.Handlers(board))
        {
            var registration = _events.Find(handler.Event);
            var raised = registration?.Event;
            var builtIn = raised == typeof(Next) || raised == typeof(Entered) || raised == typeof(Clicked) || raised == typeof(Done);
            var from = handler.From;
            var component = from is null ? null : components.GetValueOrDefault(Anchor.OnComponent.Parse(from).Id);
            var action = from is null ? null : actions.GetValueOrDefault(from);
            var componentRaises = component is not null && raised is not null && _components.Find(component)?.Raises.Contains(raised) == true;
            var actionRaises = action is not null && raised is not null && _stepActions.Find(action)?.Raises.Contains(raised) == true;
            IReadOnlyList<string> raisers = raised is null ? [] : [.. _components.All.Where(each => each.Raises.Contains(raised)).Select(each => each.Name), .. _stepActions.All.Where(each => each.Raises.Contains(raised)).Select(each => each.Name)];
            var others = raisers.Count > 0 ? $" Pieces that raise it: {string.Join(", ", raisers)}." : $" No piece raises {handler.Event} yet.";

            if (registration is null)
                context.AddFailure(new ValidationFailure($"{path}.event", $"There is no event '{handler.Event}'. The events are: {events}."));

            if (handler.Do is not { Count: > 0 } && handler.Go is null)
                context.AddFailure(new ValidationFailure(path, "A handler needs a do, a go or both: the actions to start when it hears the event, or where the board goes then, such as \"go\": \"next\"."));

            if (handler.Match is not null && registration is { Match: null })
                context.AddFailure(new ValidationFailure($"{path}.match", $"The event '{handler.Event}' has no match, so a handler for it hears every {handler.Event}. Take match away."));

            if (handler.Match is not null && registration?.Match is { } type && !type.IsInstanceOfType(handler.Match))
                context.AddFailure(new ValidationFailure($"{path}.match", $"A match for '{handler.Event}' is read into a {type.Name}, not a {handler.Match.GetType().Name}."));

            if (handler.Go is { } go && go is not ("next" or "back" or "end") && !states.Contains(go))
                context.AddFailure(new ValidationFailure($"{path}.go", $"There is no state '{go}' to go to. {goes}"));

            if (from is null || registration is null)
                continue;

            if (raised == typeof(Next))
                context.AddFailure(new ValidationFailure($"{path}.from", "The board raises next itself, so it comes from nothing on the board. Take from away."));

            if (raised == typeof(Entered) && !states.Contains(from))
                context.AddFailure(new ValidationFailure($"{path}.from", $"The entered event comes from the state being entered, and there is no state '{from}'. Name a state's id, or take from away to hear every state entered."));

            if (raised == typeof(Clicked) && component is null)
                context.AddFailure(new ValidationFailure($"{path}.from", $"The clicked event comes from a component or a part of one, and there is no component '{Anchor.OnComponent.Parse(from).Id}' on the board."));

            if (raised == typeof(Done) && action is null)
                context.AddFailure(new ValidationFailure($"{path}.from", $"The done event comes from an action, and no action on the board has the id '{from}'. Give the action an \"id\" and name it here."));

            if (!builtIn && component is null && action is null)
                context.AddFailure(new ValidationFailure($"{path}.from", $"There is no action or component '{from}' on the board to raise {handler.Event}{(states.Contains(from) ? $"; '{from}' is a state, and a state raises only entered" : "")}.{others}"));

            if (!builtIn && (component is not null || action is not null) && !componentRaises && !actionRaises)
                context.AddFailure(new ValidationFailure($"{path}.from", $"'{from}' is a {(action is not null ? _stepActions.Find(action)?.Name : _components.Find(component!)?.Name) ?? "piece"}, which never raises {handler.Event}, so this handler would never hear it.{others}"));
        }
    }

    /// <summary>
    /// Adds a failure for each state, at any depth, whose hold is outside 500 to 600000 milliseconds, each action, a
    /// state's or a handler's, whose after is outside 0 to 10000 milliseconds, each handler whose own after, which delays
    /// its go, is outside that range too, and each kept action that shows a view, since a view shows during its own state
    /// alone.
    /// </summary>
    private void CheckTimeline(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        foreach (var (state, path, _) in StateTree.States(board).Where(each => each.State.Hold is { } hold && (hold < 500 || hold > 600000)))
            context.AddFailure(new ValidationFailure($"{path}.hold", $"A state's hold is how long it plays before the board moves on, in milliseconds from 500 to 600000, not {state.Hold}. Give one in that range, or leave it out to wait for the person."));

        foreach (var (handler, path) in StateTree.Handlers(board).Where(each => each.Handler.After is { } after && (after < 0 || after > 10000)))
            context.AddFailure(new ValidationFailure($"{path}.after", $"A handler's after is how long after the event the board goes, in milliseconds from 0 to 10000, not {handler.After}. Give one in that range, or leave it out to go at once."));

        foreach (var (action, path) in StateTree.Actions(board))
        {
            var registration = _stepActions.Find(action);

            if (action.After is { } after && (after < 0 || after > 10000))
                context.AddFailure(new ValidationFailure($"{path}.after", $"An action's after is how long after it is started it begins, in milliseconds from 0 to 10000, not {after}. Give one in that range, or leave it out to begin at once."));

            if (action.Keep == true && registration?.View is not null)
                context.AddFailure(new ValidationFailure($"{path}.keep", $"A {registration.Name} shows a view, which only shows during its own state, so it can't be kept. Take keep away, and repeat the {registration.Name} in each state that should show it."));
        }
    }

    /// <summary>
    /// Adds a failure for each action with a side that shows no view, or whose view is placed at a point on the board
    /// rather than beside a component, since a side only says where a view goes around the component it is anchored on.
    /// </summary>
    private void CheckSides(BoardSpec board, ValidationContext<BoardSpec> context)
    {
        foreach (var (action, path) in StateTree.Actions(board))
        {
            var registration = _stepActions.Find(action);
            var place = registration?.FindPlace(action);

            if (action.ViewSide is null || registration is null)
                continue;

            if (registration.View is null || place is null)
                context.AddFailure(new ValidationFailure($"{path}.side", $"A {registration.Name} shows no view beside a component, so it has no side. Take side away."));

            if (place?.At is Anchor.AtPoint)
                context.AddFailure(new ValidationFailure($"{path}.side", $"This {registration.Name} is placed at a point on the board, where its view sits with its top left corner on the point, so side does nothing. Anchor it on a component, or take side away."));
        }
    }

    /// <summary>
    /// Adds a failure for each repeated component id or one with a <c>#</c>, which marks a part, for each camera id or
    /// reference in a component or step action that is not on the board, for each part anchor to a part its component
    /// doesn't have, a handler's from among them, for each camera rectangle without a width and height above 0, for each effect that fails its own
    /// check against the component it lands on, for each effect an action applies that isn't registered or lands on a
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

        foreach (var (state, path, _) in StateTree.States(board))
        {
            var camera = state.Camera ?? [];
            var areas = state.CameraAreas ?? [];

            for (var j = 0; j < camera.Count; j++)
            {
                var framed = Anchor.OnComponent.Parse(camera[j]);

                if (!components.ContainsKey(framed.Id))
                    context.AddFailure(new ValidationFailure($"{path}.camera[{j}]", $"There is no component '{framed.Id}' on the board."));

                if (partProblem(framed.Id, framed.Part) is { } problem)
                    context.AddFailure(new ValidationFailure($"{path}.camera[{j}]", problem));
            }

            // Rectangles come after the ids, the way the board writes the camera back. Reading already refuses one read
            // from JSON at its own place, so this only catches a board built in code.
            foreach (var (area, j) in areas.Select((area, j) => (area, j)).Where(each => !(each.area.Width > 0 && each.area.Height > 0)))
                context.AddFailure(new ValidationFailure($"{path}.camera[{camera.Count + j}]", $"A camera rectangle needs a width and a height above 0, in board units, not {area.Width} by {area.Height}."));
        }

        // A handler's from names a part only for an event a component raises; a missing component is reported with the
        // handlers.
        foreach (var (handler, path) in StateTree.Handlers(board).Where(each => each.Handler.From is not null && _events.Find(each.Handler.Event)?.Event is { } raised && raised != typeof(Next) && raised != typeof(Entered) && raised != typeof(Done)))
        {
            var heard = Anchor.OnComponent.Parse(handler.From!);

            if (partProblem(heard.Id, heard.Part) is { } problem)
                context.AddFailure(new ValidationFailure($"{path}.from", problem));
        }

        foreach (var (action, path) in StateTree.Actions(board))
        {
            var references = _stepActions.FindReferences(action, path);
            var referenced = references.Select(reference => reference.Path).ToHashSet(StringComparer.Ordinal);

            foreach (var reference in references)
            {
                if (!components.ContainsKey(reference.Id))
                    context.AddFailure(new ValidationFailure(reference.Path, $"There is no component '{reference.Id}' on the board."));

                if (partProblem(reference.Id, reference.Part) is { } problem)
                    context.AddFailure(new ValidationFailure(reference.Path, problem));
            }

            foreach (var applied in _stepActions.FindEffects(action, path))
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
