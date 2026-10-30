using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Reads a whole board, with its components looked up in the <see cref="ComponentCatalog"/> and its states and handlers
/// read by the <see cref="StateReader"/>.
/// </summary>
/// <remarks>Builds the reader, which reads components with <paramref name="components"/> and states and handlers with <paramref name="states"/>.</remarks>
public sealed class BoardReader(ComponentCatalog components, StateReader states)
{
    private readonly ComponentCatalog _components = components;
    private readonly StateReader _states = states;

    /// <summary>
    /// Reads a board, with its title, canvas, components, states and handlers, or gives back what is wrong. The board is
    /// the outermost value, so problems are at paths such as <c>components[3].type</c>.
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

        var hasDrawable = json.TryGetProperty("drawable", out var drawableJson);
        bool? drawable = drawableJson.ValueKind switch { JsonValueKind.True => true, JsonValueKind.False => false, _ => null };

        if (hasDrawable && drawableJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.True or JsonValueKind.False))
            problems.Add(new Problem("drawable", "A board's drawable must be true or false."));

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

        var hasStates = json.TryGetProperty("states", out var statesJson);
        List<StateSpec>? states = statesJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasStates && statesJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem("states", "A board's states must be a list of states."));

        if (states is not null)
        {
            var i = 0;

            foreach (var entry in statesJson.EnumerateArray())
            {
                var read = _states.Read(entry, $"states[{i}]");

                if (read is ReadResult<StateSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<StateSpec>.Read { Spec: var state })
                    states.Add(state);

                i++;
            }
        }

        var hasOn = json.TryGetProperty("on", out var onJson);
        List<HandlerSpec>? on = onJson.ValueKind == JsonValueKind.Array ? [] : null;

        if (hasOn && onJson.ValueKind is not (JsonValueKind.Null or JsonValueKind.Array))
            problems.Add(new Problem("on", "A board's on must be a list of handlers heard in every state, such as [{ \"event\": \"clicked\", \"from\": \"database\", \"go\": \"about-disks\" }]."));

        if (on is not null)
        {
            var i = 0;

            foreach (var entry in onJson.EnumerateArray())
            {
                var read = _states.ReadHandler(entry, $"on[{i}]");

                if (read is ReadResult<HandlerSpec>.Failed failed)
                    problems.AddRange(failed.Problems);

                if (read is ReadResult<HandlerSpec>.Read { Spec: var handler })
                    on.Add(handler);

                i++;
            }
        }

        if (problems.Count > 0)
            return ReadResult<BoardSpec>.Fail(problems);

        return new BoardSpec { Title = title, Canvas = canvas, Drawable = drawable, Components = components, States = states, On = on };
    }
}
