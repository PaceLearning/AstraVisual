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
    /// Reads one step, with its title, notes, camera and actions, or gives back what is wrong at <paramref name="path"/>.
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

        if (hasCamera && cameraJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(cameraPath, "A step's camera must be a list of component ids."));

        if (camera is not null)
        {
            var i = 0;

            foreach (var entry in cameraJson.EnumerateArray())
            {
                if (entry.ValueKind != JsonValueKind.String)
                    problems.Add(new Problem($"{cameraPath}[{i}]", "A camera entry must be a component id."));

                if (entry.ValueKind == JsonValueKind.String)
                    camera.Add(entry.GetString()!);

                i++;
            }
        }

        var doPath = JsonPaths.Property(path, "do");
        var hasDo = json.TryGetProperty("do", out var doJson);
        List<StepActionSpec>? actions = doJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasDo && doJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem(doPath, "A step's do must be a list of step actions."));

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

        if (problems.Count > 0)
            return ReadResult<StepSpec>.Fail(problems);

        return new StepSpec { Title = title, Notes = notes, Camera = camera, Do = actions };
    }
}
