using System.Buffers;
using System.Text;
using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Writes a whole board back as the JSON <see cref="BoardReader"/> reads, each component, step action and handler's match
/// written by the registration it was read with, so a board a person drew can be saved and read again, or handed to the
/// AI.
/// </summary>
/// <remarks>
/// Builds the writer, which writes components with <paramref name="components"/>, step actions with
/// <paramref name="stepActions"/> and handlers' matches with <paramref name="events"/>.
/// </remarks>
public sealed class BoardWriter(ComponentCatalog components, StepActionCatalog stepActions, EventCatalog events)
{
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;
    private readonly EventCatalog _events = events;

    /// <summary>
    /// Writes <paramref name="board"/> as JSON, its handlers before its states. Fields without a value are left out, the
    /// way the AI writes a board, and so is a component or step action whose type isn't registered, since nothing could
    /// read it back.
    /// </summary>
    public string Write(BoardSpec board)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using var writer = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true });

        writer.WriteStartObject();

        if (board.Title is not null)
            writer.WriteString("title", board.Title);

        if (board.Canvas is { } canvas)
        {
            writer.WriteStartObject("canvas");
            writer.WriteNumber("width", canvas.Width);
            writer.WriteNumber("height", canvas.Height);
            writer.WriteEndObject();
        }

        if (board.Drawable is { } drawable)
            writer.WriteBoolean("drawable", drawable);

        writer.WriteStartArray("components");

        foreach (var component in board.Components)
        {
            var registration = _components.Find(component);

            if (registration?.Write(component) is not { } json)
                continue;

            writer.WriteStartObject();
            writer.WriteString("type", registration.Name);

            foreach (var property in json.EnumerateObject().Where(property => property.Value.ValueKind != JsonValueKind.Null))
                property.WriteTo(writer);

            writer.WriteEndObject();
        }

        writer.WriteEndArray();

        // A list of step actions, under a state's actions or a handler's do.
        void WriteActions(string name, IReadOnlyList<StepActionSpec> actions)
        {
            writer.WriteStartArray(name);

            foreach (var action in actions)
            {
                var registration = _stepActions.Find(action);

                if (registration?.Write(action) is not { } json)
                    continue;

                writer.WriteStartObject();
                writer.WriteString("do", registration.Name);

                foreach (var property in json.EnumerateObject().Where(property => property.Value.ValueKind != JsonValueKind.Null))
                    property.WriteTo(writer);

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        // A list of handlers, under a state's on or the board's. A handler whose event isn't registered is written
        // without its match, since nothing could read the match back.
        void WriteHandlers(IReadOnlyList<HandlerSpec> handlers)
        {
            writer.WriteStartArray("on");

            foreach (var handler in handlers)
            {
                var match = handler.Match is null ? null : _events.Find(handler.Event)?.WriteMatch(handler.Match);

                writer.WriteStartObject();
                writer.WriteString("event", handler.Event);

                if (handler.From is not null)
                    writer.WriteString("from", handler.From);

                if (match is { } written)
                {
                    writer.WriteStartObject("match");

                    foreach (var property in written.EnumerateObject().Where(property => property.Value.ValueKind != JsonValueKind.Null))
                        property.WriteTo(writer);

                    writer.WriteEndObject();
                }

                if (handler.Do is not null)
                    WriteActions("do", handler.Do);

                if (handler.Go is not null)
                    writer.WriteString("go", handler.Go);

                if (handler.After is { } after)
                    writer.WriteNumber("after", after);

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        // A list of states, each with the states inside it.
        void WriteStates(IReadOnlyList<StateSpec> states)
        {
            writer.WriteStartArray("states");

            foreach (var state in states)
            {
                writer.WriteStartObject();

                if (state.Id is not null)
                    writer.WriteString("id", state.Id);

                if (state.Title is not null)
                    writer.WriteString("title", state.Title);

                if (state.Notes is not null)
                    writer.WriteString("notes", state.Notes);

                if (state.Camera is not null || state.CameraAreas is not null)
                {
                    writer.WriteStartArray("camera");

                    foreach (var id in state.Camera ?? [])
                        writer.WriteStringValue(id);

                    foreach (var area in state.CameraAreas ?? [])
                    {
                        writer.WriteStartObject();
                        writer.WriteNumber("x", area.X);
                        writer.WriteNumber("y", area.Y);
                        writer.WriteNumber("width", area.Width);
                        writer.WriteNumber("height", area.Height);
                        writer.WriteEndObject();
                    }

                    writer.WriteEndArray();
                }

                if (state.Actions is not null)
                    WriteActions("actions", state.Actions);

                if (state.Hold is { } hold)
                    writer.WriteNumber("hold", hold);

                if (state.Wait is { } wait)
                    writer.WriteBoolean("wait", wait);

                if (state.On is not null)
                    WriteHandlers(state.On);

                if (state.States is not null)
                    WriteStates(state.States);

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        if (board.On is not null)
            WriteHandlers(board.On);

        if (board.States is not null)
            WriteStates(board.States);

        writer.WriteEndObject();
        writer.Flush();

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
