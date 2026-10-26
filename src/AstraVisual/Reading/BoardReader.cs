using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads a whole board, with its components looked up in the <see cref="ComponentCatalog"/> and its steps read by the
/// <see cref="StepReader"/>.
/// </summary>
/// <remarks>Builds the reader, which reads components with <paramref name="components"/> and steps with <paramref name="steps"/>.</remarks>
public sealed class BoardReader(ComponentCatalog components, StepReader steps)
{
    private readonly ComponentCatalog _components = components;
    private readonly StepReader _steps = steps;

    /// <summary>
    /// Reads a board, with its title, canvas, components and steps, or gives back what is wrong. The board is the
    /// outermost value, so problems are at paths such as <c>components[3].type</c>.
    /// </summary>
    public ReadResult<BoardSpec> Read(JsonElement json)
    {
        if (json.ValueKind != JsonValueKind.Object)
            return ReadResult<BoardSpec>.Fail("", "A board must be a JSON object.");


        var problems = new List<Problem>();

        var hasTitle = json.TryGetProperty("title", out var titleJson);
        var title = titleJson.ValueKind == JsonValueKind.String ? titleJson.GetString() : null;

        if (hasTitle && titleJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.String))
            problems.Add(new Problem("title", "A board's title must be text."));

        var hasCanvas = json.TryGetProperty("canvas", out var canvasJson);
        var isSize = canvasJson.ValueKind == JsonValueKind.Object;
        var hasWidth = JsonValues.TryNumber(canvasJson, "width", out var width);
        var hasHeight = JsonValues.TryNumber(canvasJson, "height", out var height);
        Size? canvas = hasWidth && hasHeight ? new Size(width, height) : null;

        if (hasCanvas && canvasJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Object))
            problems.Add(new Problem("canvas", "A board's canvas must be a size, such as { \"width\": 1200, \"height\": 600 }."));


        if (isSize && !hasWidth)
            problems.Add(new Problem("canvas.width", "A canvas needs a width, as a number."));

        if (isSize && !hasHeight)
            problems.Add(new Problem("canvas.height", "A canvas needs a height, as a number."));

        json.TryGetProperty("components", out var componentsJson);
        var hasComponents = componentsJson.ValueKind == JsonValueKind.Array;
        var components = new List<ComponentSpec>();
        if (!hasComponents)
            problems.Add(new Problem("components", "A board needs \"components\", a list of what is drawn on it. An empty board is []."));

        if (hasComponents)
        {
            var i = 0;
            foreach (var entry in componentsJson.EnumerateArray())
            {
                var read = _components.Read(entry, $"components[{i}]");

                if (read is ReadResult<ComponentSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<ComponentSpec>.Read { Spec: var component })
                    components.Add(component);

                i++;
            }
        }

        var hasSteps = json.TryGetProperty("steps", out var stepsJson);
        List<StepSpec>? steps = stepsJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasSteps && stepsJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem("steps", "A board's steps must be a list of steps."));

        if (steps is not null)
        {
            var i = 0;

            foreach (var entry in stepsJson.EnumerateArray())
            {
                var read = _steps.Read(entry, $"steps[{i}]");

                if (read is ReadResult<StepSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<StepSpec>.Read { Spec: var step })
                    steps.Add(step);

                i++;
            }
        }

        if (problems.Count > 0)
            return ReadResult<BoardSpec>.Fail(problems);

        return new BoardSpec { Title = title, Canvas = canvas, Components = components, Steps = steps };
    }
}
