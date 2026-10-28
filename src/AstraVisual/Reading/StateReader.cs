using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads the states of a board, with their nested states and their handlers, the actions looked up in the
/// <see cref="StepActionCatalog"/> and each handler's match read into the record its event registered in the
/// <see cref="EventCatalog"/>.
/// </summary>
/// <remarks>Builds the reader, which reads step actions with <paramref name="stepActions"/> and events with <paramref name="events"/>.</remarks>
public sealed class StateReader(StepActionCatalog stepActions, EventCatalog events)
{
    private readonly StepActionCatalog _stepActions = stepActions;
    private readonly EventCatalog _events = events;

    /// <summary>
    /// Reads one state, with its id, title, notes, camera, actions, hold, handlers, child states and wait, or gives back
    /// what is wrong at <paramref name="path"/>, such as <c>states[1].states[0].on[2].event</c>.
    /// </summary>
    public ReadResult<StateSpec> Read(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<StateSpec>.Fail(path, "A state must be a JSON object.");

        var problems = new List<Problem>();

        var hasId = json.TryGetProperty("id", out var idJson);
        var id = idJson.ValueKind == JsonValueKind.String ? idJson.GetString() : null;

        if (hasId && idJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "id"), "A state's id must be text, such as \"ask\"."));

        var hasTitle = json.TryGetProperty("title", out var titleJson);
        var title = titleJson.ValueKind == JsonValueKind.String ? titleJson.GetString() : null;

        if (hasTitle && titleJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "title"), "A state's title must be text."));

        var hasNotes = json.TryGetProperty("notes", out var notesJson);
        var notes = notesJson.ValueKind == JsonValueKind.String ? notesJson.GetString() : null;

        if (hasNotes && notesJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "notes"), "A state's notes must be text."));

        var cameraPath = JsonPaths.Property(path, "camera");
        var hasCamera = json.TryGetProperty("camera", out var cameraJson);
        List<string>? camera = cameraJson.ValueKind == JsonValueKind.Array ? [] : null;
        List<Box> cameraAreas = [];

        if (hasCamera && cameraJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(cameraPath, "A state's camera must be a list of component ids, parts such as \"cell#nucleus\", or rectangles such as { \"x\": 100, \"y\": 80, \"width\": 300, \"height\": 200 }."));

        if (camera is not null)
        {
            var i = 0;

            foreach (var entry in cameraJson.EnumerateArray())
            {
                var entryPath = $"{cameraPath}[{i}]";
                var hasX = JsonValues.TryNumber(entry, "x", out var x);
                var hasY = JsonValues.TryNumber(entry, "y", out var y);
                var hasWidth = JsonValues.TryNumber(entry, "width", out var width);
                var hasHeight = JsonValues.TryNumber(entry, "height", out var height);

                if (entry.ValueKind is not (JsonValueKind.String or JsonValueKind.Object))
                    problems.Add(new Problem(entryPath, "A camera entry must be a component id, a part such as \"cell#nucleus\", or a rectangle such as { \"x\": 100, \"y\": 80, \"width\": 300, \"height\": 200 }."));

                if (entry.ValueKind == JsonValueKind.Object && !(hasX && hasY && hasWidth && hasHeight))
                    problems.Add(new Problem(entryPath, "A camera rectangle needs an x, a y, a width and a height, each a number in board units, such as { \"x\": 100, \"y\": 80, \"width\": 300, \"height\": 200 }."));

                if (entry.ValueKind == JsonValueKind.Object && hasX && hasY && hasWidth && hasHeight && !(width > 0 && height > 0))
                    problems.Add(new Problem(entryPath, $"A camera rectangle needs a width and a height above 0, in board units, not {width} by {height}."));

                if (entry.ValueKind == JsonValueKind.Object && hasX && hasY && hasWidth && hasHeight)
                    cameraAreas.Add(new Box(x, y, width, height));

                if (entry.ValueKind == JsonValueKind.String)
                    camera.Add(entry.GetString()!);

                i++;
            }
        }

        var actionsPath = JsonPaths.Property(path, "actions");
        var hasActions = json.TryGetProperty("actions", out var actionsJson);
        List<StepActionSpec>? actions = actionsJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasActions && actionsJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(actionsPath, "A state's actions must be a list of step actions."));

        if (actions is not null)
        {
            var i = 0;

            foreach (var entry in actionsJson.EnumerateArray())
            {
                var read = _stepActions.Read(entry, $"{actionsPath}[{i}]");

                if (read is ReadResult<StepActionSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<StepActionSpec>.Read { Spec: var action })
                    actions.Add(action);

                i++;
            }
        }

        var hasHold = json.TryGetProperty("hold", out var holdJson);
        int? hold = holdJson.ValueKind == JsonValueKind.Number && holdJson.TryGetInt32(out var milliseconds) ? milliseconds : null;

        if (hasHold && holdJson.ValueKind != JsonValueKind.Null && hold is null)
            problems.Add(new Problem(JsonPaths.Property(path, "hold"), "A state's hold must be a whole number of milliseconds, such as 3000, or left out."));

        var onPath = JsonPaths.Property(path, "on");
        var hasOn = json.TryGetProperty("on", out var onJson);
        List<HandlerSpec>? on = onJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasOn && onJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(onPath, "A state's on must be a list of handlers, such as [{ \"event\": \"clicked\", \"from\": \"cache\", \"go\": \"right\" }]."));

        if (on is not null)
        {
            var i = 0;

            foreach (var entry in onJson.EnumerateArray())
            {
                var read = ReadHandler(entry, $"{onPath}[{i}]");

                if (read is ReadResult<HandlerSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<HandlerSpec>.Read { Spec: var handler })
                    on.Add(handler);

                i++;
            }
        }

        var statesPath = JsonPaths.Property(path, "states");
        var hasStates = json.TryGetProperty("states", out var statesJson);
        List<StateSpec>? states = statesJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasStates && statesJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(statesPath, "A state's states must be a list of the states inside it."));

        if (states is not null)
        {
            var i = 0;

            foreach (var entry in statesJson.EnumerateArray())
            {
                var read = Read(entry, $"{statesPath}[{i}]");

                if (read is ReadResult<StateSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<StateSpec>.Read { Spec: var state })
                    states.Add(state);

                i++;
            }
        }

        var hasWait = json.TryGetProperty("wait", out var waitJson);
        bool? wait = waitJson.ValueKind is JsonValueKind.True or JsonValueKind.False ? waitJson.GetBoolean() : null;

        if (hasWait && waitJson.ValueKind != JsonValueKind.Null && wait is null)
            problems.Add(new Problem(JsonPaths.Property(path, "wait"), "A state's wait must be true or false, or left out."));

        if (problems.Count > 0)
            return ReadResult<StateSpec>.Fail(problems);

        return new StateSpec { Id = id, Title = title, Notes = notes, Camera = camera, CameraAreas = cameraAreas.Count > 0 ? cameraAreas : null, Actions = actions, Hold = hold, On = on, States = states, Wait = wait };
    }

    /// <summary>
    /// Reads one handler of a state or of the board, with its event, from, match, actions, go and after, or gives back what
    /// is wrong at <paramref name="path"/>. The match is read into the record its event registered, so its problems come
    /// back at their own paths, such as <c>on[0].match.is</c>.
    /// </summary>
    public ReadResult<HandlerSpec> ReadHandler(JsonElement json, string path)
    {
        var names = string.Join(", ", _events.All.Select(registration => registration.Name));

        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<HandlerSpec>.Fail(path, "A handler must be a JSON object, such as { \"event\": \"clicked\", \"from\": \"cache\", \"go\": \"right\" }.");

        var problems = new List<Problem>();

        var eventPath = JsonPaths.Property(path, "event");
        var hasEvent = json.TryGetProperty("event", out var eventJson) && eventJson.ValueKind == JsonValueKind.String;
        var name = hasEvent ? eventJson.GetString()! : null;
        var registration = name is null ? null : _events.Find(name);

        if (!hasEvent)
            problems.Add(new Problem(eventPath, $"A handler needs an \"event\" naming what it listens for. The events are: {names}."));

        if (name is not null && registration is null)
            problems.Add(new Problem(eventPath, $"There is no event '{name}'. The events are: {names}."));

        var hasFrom = json.TryGetProperty("from", out var fromJson);
        var from = fromJson.ValueKind == JsonValueKind.String ? fromJson.GetString() : null;

        if (hasFrom && fromJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "from"), "A handler's from must be the id of the action, component, part or state the event comes from, such as \"cache\"."));

        json.TryGetProperty("match", out var matchJson);
        var hasMatch = matchJson.ValueKind is not (JsonValueKind.Undefined or JsonValueKind.Null);
        var readMatch = hasMatch ? registration?.ReadMatch(matchJson, JsonPaths.Property(path, "match")) : null;
        var match = readMatch is ReadResult<object>.Read { Spec: var matched } ? matched : null;

        if (readMatch is ReadResult<object>.Failed { Problems: var matchProblems })
            problems.AddRange(matchProblems);

        var doPath = JsonPaths.Property(path, "do");
        var hasDo = json.TryGetProperty("do", out var doJson);
        List<StepActionSpec>? actions = doJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasDo && doJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(doPath, "A handler's do must be a list of step actions to start when it hears the event."));

        if (actions is not null)
        {
            var i = 0;

            foreach (var entry in doJson.EnumerateArray())
            {
                var read = _stepActions.Read(entry, $"{doPath}[{i}]");

                if (read is ReadResult<StepActionSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<StepActionSpec>.Read { Spec: var action })
                    actions.Add(action);

                i++;
            }
        }

        var hasGo = json.TryGetProperty("go", out var goJson);
        var go = goJson.ValueKind == JsonValueKind.String ? goJson.GetString() : null;

        if (hasGo && goJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "go"), "A handler's go must be a state id, \"next\", \"back\" or \"end\"."));

        var hasAfter = json.TryGetProperty("after", out var afterJson);
        int? after = afterJson.ValueKind == JsonValueKind.Number && afterJson.TryGetInt32(out var milliseconds) ? milliseconds : null;

        if (hasAfter && afterJson.ValueKind != JsonValueKind.Null && after is null)
            problems.Add(new Problem(JsonPaths.Property(path, "after"), "A handler's after must be a whole number of milliseconds, such as 600, or left out."));

        // A do or go of the wrong kind is reported above, so this only speaks when both are missing or empty.
        if (actions is not { Count: > 0 } && doJson.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null or JsonValueKind.Array && goJson.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
            problems.Add(new Problem(path, "A handler needs a do, a go or both: the actions to start when it hears the event, or where the board goes then, such as \"go\": \"next\"."));

        if (problems.Count > 0)
            return ReadResult<HandlerSpec>.Fail(problems);

        return new HandlerSpec { Event = name!, From = from, Match = match, Do = actions, Go = go, After = after };
    }
}
