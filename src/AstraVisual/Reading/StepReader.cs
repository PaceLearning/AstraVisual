using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads the steps of a board, with their actions looked up in the <see cref="StepActionCatalog"/>.
/// </summary>
/// <remarks>Builds the reader, which reads step actions with <paramref name="stepActions"/>.</remarks>
public sealed class StepReader(StepActionCatalog stepActions)
{
    private readonly StepActionCatalog _stepActions = stepActions;

    /// <summary>
    /// Reads one step, with its title, notes, camera, actions and hold, or gives back what is wrong at <paramref name="path"/>.
    /// </summary>
    public ReadResult<StepSpec> Read(JsonElement json, string path)
    {
        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<StepSpec>.Fail(path, "A step must be a JSON object.");

        var problems = new List<Problem>();

        var hasTitle = json.TryGetProperty("title", out var titleJson);
        var title = titleJson.ValueKind == JsonValueKind.String ? titleJson.GetString() : null;

        if (hasTitle && titleJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "title"), "A step's title must be text."));

        var hasNotes = json.TryGetProperty("notes", out var notesJson);
        var notes = notesJson.ValueKind == JsonValueKind.String ? notesJson.GetString() : null;

        if (hasNotes && notesJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem(JsonPaths.Property(path, "notes"), "A step's notes must be text."));

        var cameraPath = JsonPaths.Property(path, "camera");
        var hasCamera = json.TryGetProperty("camera", out var cameraJson);
        List<string>? camera = cameraJson.ValueKind == JsonValueKind.Array ? [] : null;
        List<Box> cameraAreas = [];

        if (hasCamera && cameraJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(cameraPath, "A step's camera must be a list of component ids, parts such as \"cell#nucleus\", or rectangles such as { \"x\": 100, \"y\": 80, \"width\": 300, \"height\": 200 }."));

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
            problems.Add(new Problem(actionsPath, "A step's actions must be a list of step actions."));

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
            problems.Add(new Problem(JsonPaths.Property(path, "hold"), "A step's hold must be a whole number of milliseconds, such as 3000, or left out."));

        if (problems.Count > 0)
            return ReadResult<StepSpec>.Fail(problems);

        return new StepSpec { Title = title, Notes = notes, Camera = camera, CameraAreas = cameraAreas.Count > 0 ? cameraAreas : null, Actions = actions, Hold = hold };
    }
}
