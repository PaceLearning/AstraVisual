using System.Buffers;
using System.Text;
using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Writes a whole board back as the JSON <see cref="BoardReader"/> reads, each component and step action written by the
/// registration it was read with, so a board a person drew can be saved and read again, or handed to the AI.
/// </summary>
/// <remarks>Builds the writer, which writes components with <paramref name="components"/> and step actions with <paramref name="stepActions"/>.</remarks>
public sealed class BoardWriter(ComponentCatalog components, StepActionCatalog stepActions)
{
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;

    /// <summary>
    /// Writes <paramref name="board"/> as JSON. Fields without a value are left out, the way the AI writes a board, and so
    /// is a component or step action whose type isn't registered, since nothing could read it back.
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

        if (board.Steps is not null)
        {
            writer.WriteStartArray("steps");

            foreach (var step in board.Steps)
            {
                writer.WriteStartObject();

                if (step.Title is not null)
                    writer.WriteString("title", step.Title);

                if (step.Notes is not null)
                    writer.WriteString("notes", step.Notes);

                if (step.Camera is not null || step.CameraAreas is not null)
                {
                    writer.WriteStartArray("camera");

                    foreach (var id in step.Camera ?? [])
                        writer.WriteStringValue(id);

                    foreach (var area in step.CameraAreas ?? [])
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

                if (step.Actions is not null)
                {
                    writer.WriteStartArray("actions");

                    foreach (var action in step.Actions)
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

                if (step.Hold is { } hold)
                    writer.WriteNumber("hold", hold);

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }

        writer.WriteEndObject();
        writer.Flush();

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
