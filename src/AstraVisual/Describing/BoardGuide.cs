using System.Buffers;
using System.Text;
using System.Text.Json;

namespace AstraVisual;

/// <summary>
/// Writes the guide the AI reads before it writes a board: the board's own format, the fields every component has, then
/// each piece the app registered, with what it is for, what its fields mean, the events it raises and an example, from
/// its descriptor, and how states and events make a board react, with every event a handler can listen for.
/// </summary>
/// <remarks>
/// Builds the guide from the pieces in <paramref name="components"/> and <paramref name="stepActions"/> and the events in
/// <paramref name="events"/>.
/// </remarks>
public sealed class BoardGuide(ComponentCatalog components, StepActionCatalog stepActions, EventCatalog events)
{
    private readonly ComponentCatalog _components = components;
    private readonly StepActionCatalog _stepActions = stepActions;
    private readonly EventCatalog _events = events;

    /// <summary>The whole guide, as text for the AI.</summary>
    public string Write()
    {
        var colours = string.Join(", ", Enum.GetNames<Palette>().Select(name => name.ToLowerInvariant()));
        var guide = new StringBuilder();
        Type[] builtIn = [typeof(Next), typeof(Entered), typeof(Clicked), typeof(Done)];
        // The line under a piece that names the events its view raises, by their names in JSON.
        Func<IReadOnlyList<Type>, string?> raises = types => types.Count == 0 ? null : $"Raises: {string.Join(", ", types.Select(type => _events.Find(type)?.Name ?? type.Name))}. A handler hears them with this piece's id as its from.";

        guide.AppendLine("""
            # Writing an AstraVisual board

            A board is one JSON object:
            { "title": "...", "canvas": { "width": 1200, "height": 600 }, "components": [ ... ], "states": [ ... ], "on": [ ... ] }

            - "title" (text, optional): the board's title.
            - "canvas" (a size, optional): how big the board is, in board units; without one, it grows to fit what is on it.
            - "drawable" (true or false, optional): whether a reader may draw on the board with the tools the app gives them, such as a pen or a sticky note; without it, the board can only be looked at.
            - "components" (a list, required): everything drawn on the board.
            - "states" (a list, optional): the states the board can be in, which it plays one after another when the person presses Next, like slides, unless a handler goes elsewhere.
            - "on" (a list, optional): handlers heard in every state, after those of the current state and its parents; see States and events.

            Places and sizes are in board units, with x across and y down from the top left of the board.

            ## Every component

            A component is a JSON object named by "type", with these fields besides its own:
            - "id" (text, required): its id, unique on the board, which lines and states use to point at it.
            - "at" (a place, optional): where its top left corner sits; without one, the board lays it out.
            - "size" (a size, optional): how big it is; without one, its type's default size.
            """);
        guide.AppendLine($"""- "colour" (a colour name, optional): one of {colours}; without one, ink.""");
        guide.AppendLine("""

            ## Anchors and parts

            An anchor says where something is fixed, such as a line's end or the view a step action shows. It is a component id,
            such as "cache", a place on the board, such as { "x": 40, "y": 40 }, or a part of a component: its id, a # and the
            part's name or its position counting from 1, such as "cell#nucleus" or "search#4". A view anchored on a part goes
            beside that part instead of beside the whole component, a line anchored on one ends at it, and a camera given one
            frames it. A component type lists its parts below when it has them, and a part it doesn't have fails checking, with
            the parts it has. Where the board can't find a part on the board, a view, line or camera anchored on it uses the
            whole component instead.
            """.TrimEnd());
        guide.AppendLine();
        guide.AppendLine("## Components");

        foreach (var registration in _components.All)
        {
            var piece = registration.Describe();

            guide.AppendLine();
            guide.AppendLine($"""### "{piece.Name}" """.TrimEnd());

            if (piece.Purpose is not null)
                guide.AppendLine(piece.Purpose);

            guide.Append(Fields(piece.Fields, ""));

            if (piece.HasParts)
                guide.AppendLine($"""Parts: it has parts, which come from its own fields in order; anchor on one with its id, a # and the part's position counting from 1 or its name, such as "id#1" for the first.{(piece.ExampleParts is { Count: > 0 } named ? $" The example's parts are: {string.Join(", ", named.Select((part, i) => $"{i + 1} {part}"))}." : "")}""");

            if (raises(registration.Raises) is { } raised)
                guide.AppendLine(raised);

            if (piece.Example is { } example)
                guide.AppendLine($"Example: {Written("type", piece.Name, example)}");
        }

        guide.AppendLine("""

            ## States

            A state is a JSON object:
            - "id" (text, optional): its id, unique on the board across every list of states, such as "ask", which a handler's go names; without one, it is named by its place, such as states[2]. Once the board uses "on" or states inside states, every state needs an id, and checking fails without one.
            - "title" (text, optional): its title, shown in the presentation's outline.
            - "notes" (text, optional): notes for whoever presents it, never shown on the board.
            - "camera" (a list, optional): what the state is about, which the camera frames; without one, the whole board. Each entry is a component id, such as "heart", a part of a component, such as "heart#2" or "heart#valve", or a rectangle of the board in board units, such as { "x": 100, "y": 80, "width": 300, "height": 200 }, with a width and height above 0. The camera fits them all together, with a small margin, and fades back the components outside them: a component stays in focus when it is named, when one of its parts is, or when it overlaps a rectangle.
            - "actions" (a list, optional): what happens when the state is entered, each a JSON object named by "do".
            - "hold" (a number, optional): how long the state plays before the board moves on to the next state by itself, in milliseconds from 500 to 600000; without one, the board waits for the person. It never moves on while the person has paused the board or once they press, scroll or type on it. A state with states inside it takes no hold; give one to the states inside it.
            - "on" (a list, optional): handlers saying what the state does when an event is raised while it, or a state inside it, is current; see States and events.
            - "states" (a list, optional): the states inside it. Entering it enters the first of them, and it is never current on its own.
            - "wait" (true or false, optional): with true, Next does nothing while the state is current, so the reader moves on only by doing what a handler listens for; give such a state a handler with a go. A state with states inside it takes no wait; give it to the states inside it.
              Example: { "id": "fill", "title": "Fill", "camera": ["heart"], "hold": 3000 }
              Example: { "id": "valve", "title": "The valve", "camera": ["heart#valve", { "x": 600, "y": 120, "width": 200, "height": 160 }] }

            ## Every step action

            A step action is a JSON object named by "do", with these fields besides its own:
            - "id" (text, optional): its id, unique on the board, such as "q", so the board can say which action an event came from.
            - "keep" (true or false, optional): with true, the effects the action applies stay on in every later state, until a later action applies the same effect to the same component; that later action replaces it, and without keep of its own it ends with its state. Jumping straight to a state shows the same kept effects as playing up to it. Only an action that applies effects can be kept: one that shows a view, such as a popup, shows during its own state alone, and keep on it fails checking, so repeat it in each state that should show it.
              Example: { "do": "highlight", "components": ["cache"], "keep": true }
            - "after" (a number, optional): how long the state plays before the action starts, in milliseconds from 0 to 10000; without one, it starts with the state. Its effects and its view appear only then, so a state can play its actions one after another. Effects kept from earlier states are on from the start of the state.
              Example: { "do": "highlight", "components": ["database"], "after": 800 }
            - "side" (text, optional): for an action that shows a view beside a component, such as a popup, which side of that component the view goes on: "left", "right", "above", "below", or "auto"; without one, the side its type uses, said under it below. A view to the left or right lines up with the component's top, and one above or below with its left edge. "auto" picks the side where the most free room is left once the view is in, so the view covers as little of the board as it can; use it when you don't know what is around the component. Several views on the same side of the same component stack. Side on an action without a view, or with its view at a place on the board, fails checking.
              Example: { "do": "popup", "at": "cache", "text": "Hits stay in memory", "side": "auto" }

            ## Step actions
            """);

        foreach (var registration in _stepActions.All)
        {
            var piece = registration.Describe();

            guide.AppendLine();
            guide.AppendLine($"""### "{piece.Name}" """.TrimEnd());

            if (piece.Purpose is not null)
                guide.AppendLine(piece.Purpose);

            guide.Append(Fields(piece.Fields, ""));

            if (registration.View is not null && registration.DefaultSide is { } side)
                guide.AppendLine($"""Its view goes {(side is Side.Right or Side.Left ? $"to the {side.ToString().ToLowerInvariant()} of" : side == Side.Auto ? "on the side with the most free room around" : $"{side.ToString().ToLowerInvariant()}")} what it is anchored on, unless "side" says otherwise.""");

            if (raises(registration.Raises) is { } raised)
                guide.AppendLine(raised);

            if (registration.ReportsDone)
                guide.AppendLine("Done: its done waits until it has finished.");

            if (piece.Example is { } example)
                guide.AppendLine($"Example: {Written("do", piece.Name, example)}");
        }

        guide.AppendLine($$"""

            ## States and events

            A board is a graph of states joined by events. Exactly one state is current, with the states it sits in. While
            it is, the reader presses Next, clicks, or answers, a piece raises an event, and the board reacts by starting
            actions or going to another state.

            - The list is the default order: with no handler that goes elsewhere, Next goes to the following state, the next
              one in its list, or when the state is the last in its list, the one after the state it sits in, and so on up.
              After the last state Next does nothing. A list of states without "on" plays one after another, like slides.
            - States inside states: a state with "states" is entered by entering its first child and left when its last
              child is left, and is never current on its own. Its camera holds while a child has none of its own, its
              actions start when it is entered and last until it is left, so it keeps an effect on across its children,
              and its handlers hear events raised in any of them. States nest at most {{StateSpec.MostDepth}} deep.
            - Back always returns the reader to the state they were in before, whatever the handlers say; no handler hears it.
            - The board keeps no answers: jumping straight to a state, or reloading on one, shows it as the lesson is
              written, the states before it played in the default order with no events. The state jumped to is entered as
              Next would enter it, so its handlers for entered and for the done of its own actions run. Put on a state
              itself anything it must always show. Back shows the state before as it was left, and raises nothing.

            A handler is a JSON object in a state's "on" or the board's "on":
            - "event" (text, required): the event it listens for, one of the events below.
            - "from" (text, optional): only the event raised by this action id, component id, part such as "cell#nucleus", or state id; without one, the event from anywhere.
            - "match" (an object, optional): only the events its fields fit, with the fields the event lists below; an event without match fields takes no match.
            - "do" (a list, optional): step actions started when the handler fires, each a JSON object named by "do", whose own "after" counts from that moment.
            - "go" (text, optional): where the board goes when the handler fires: a state id, which enters that state, or its first child; "next", the default order, as if nothing handled Next; "back", the state before, as the Back button does; or "end", which stops the board on its last picture.
            - "after" (a number, optional): how long after the event the go happens, in milliseconds from 0 to 10000, so a reaction can play before the board moves.
            A handler needs a do, a go or both.
              Example: { "event": "clicked", "from": "cache", "go": "cache-first" }
              Example: { "event": "clicked", "from": "app", "do": [ { "do": "highlight", "components": ["app"] } ] }

            Every handler that fits an event runs its do, wherever it is written: in the current state, in each state it sits
            in, and in the board's own "on". The board can go only one place, so of the fitting handlers with a go, the
            nearest moves it: the current state's before its parents', theirs before the board's, and within one list the
            first written. A handler without a match hears every event of its name from its from, so give a general handler
            a match of its own when it shouldn't also hear what a more specific one hears. Effects a handler starts end when
            the state is left, unless the action says keep.

            Every action finishes and raises done with its id as the source, so a handler for done from an action is how a
            board says "and then": give the action an "id" and the handler that "from". A piece marked "Done: its done waits
            until it has finished" raises it when its animation ends or its question is answered; any other raises it as
            soon as it starts, so give what follows an after as long as it takes.

            ### Built in events
            """);

        foreach (var registration in _events.All.Where(each => builtIn.Contains(each.Event)))
        {
            var described = registration.Describe();

            guide.AppendLine();
            guide.AppendLine($"""#### "{described.Name}" """.TrimEnd());

            if (described.Purpose is not null)
                guide.AppendLine(described.Purpose);
        }

        guide.AppendLine();
        guide.AppendLine("### The app's events");

        foreach (var registration in _events.All.Where(each => !builtIn.Contains(each.Event)))
        {
            var described = registration.Describe();
            using var handler = described.Example is { } example ? JsonDocument.Parse($$"""{ "match": {{example.GetRawText()}} }""") : null;

            guide.AppendLine();
            guide.AppendLine($"""#### "{described.Name}" """.TrimEnd());

            if (described.Purpose is not null)
                guide.AppendLine(described.Purpose);

            if (described.Match is null)
                guide.AppendLine("It has no match, so a handler for it picks it only by from.");

            if (described.Match is not null)
            {
                guide.AppendLine("Match fields:");
                guide.Append(Fields(described.Match, ""));
            }

            if (handler is not null)
                guide.AppendLine($"Example: {Written("event", described.Name, handler.RootElement)}");
        }

        if (_events.All.All(each => builtIn.Contains(each.Event)))
            guide.AppendLine("This app registers no events of its own.");

        guide.AppendLine("""

            ## Checking

            Every board is checked before anyone sees it: ids are unique, every id a piece points at is on the board, and each
            piece follows its own rules. For states and events, state ids and action ids are each unique on the board, every
            state has an id once the board uses "on" or states inside states, wait and hold sit only on states without
            states inside them, every go names a state, every handler's event is registered and its from names something that exists and raises that
            event, and a match follows its event's rules. Each problem comes back at its path, such as
            states[1].actions[0].components[0], written as a fix.
            """);

        return guide.ToString();
    }

    // One line for each field, such as - "label" (text, required): its meaning, with the fields of a record it holds on
    // lines of their own under it, indented one more step for each record deeper.
    private static string Fields(IReadOnlyList<FieldDescription> fields, string indent)
    {
        var lines = new StringBuilder();

        foreach (var field in fields)
        {
            lines.AppendLine($"""{indent}- "{field.Name}" ({Words(field.Type, field.Fields is not null ? "an object with the fields below" : field.Repeats is { } above ? above.Length == 0 ? "an object with the same fields as this piece" : $"an object with the same fields as \"{above}\" above" : null)}, {(field.Required ? "required" : "optional")}){(field.Meaning is null ? "" : ": " + field.Meaning)}""");

            if (field.Fields is not null)
                lines.Append(Fields(field.Fields, indent + "  "));
        }

        return lines.ToString();
    }

    // A type in words the AI reads, such as "a list, each a place" for a list of points, or "an object of text to text"
    // for a dictionary. A record the guide explains around it is said in the words in record, such as "an object with
    // the fields below".
    private static string Words(Type type, string? record)
    {
        var inner = Nullable.GetUnderlyingType(type) ?? type;
        var lists = new[] { typeof(IReadOnlyList<>), typeof(IReadOnlyCollection<>), typeof(IEnumerable<>), typeof(IList<>), typeof(ICollection<>), typeof(List<>), typeof(HashSet<>), typeof(IReadOnlySet<>), typeof(ISet<>) };
        var maps = new[] { typeof(IReadOnlyDictionary<,>), typeof(IDictionary<,>), typeof(Dictionary<,>) };
        var item = inner.IsArray ? inner.GetElementType() : inner.IsGenericType && lists.Contains(inner.GetGenericTypeDefinition()) ? inner.GetGenericArguments()[0] : null;
        var pair = inner.IsGenericType && maps.Contains(inner.GetGenericTypeDefinition()) ? inner.GetGenericArguments() : null;

        if (item == typeof(string))
            return "a list of text";

        if (item is not null)
            return $"a list, each {Words(item, record)}";

        if (pair is not null)
            return $"an object of {Words(pair[0], null)} to {Words(pair[1], record)}";

        return inner switch
        {
            _ when inner == typeof(string) => "text",
            _ when inner == typeof(bool) => "true or false",
            _ when inner == typeof(double) || inner == typeof(int) || inner == typeof(float) || inner == typeof(long) => "a number",
            _ when inner == typeof(Point) => """a place, { "x": 100, "y": 50 }""",
            _ when inner == typeof(Size) => """a size, { "width": 200, "height": 110 }""",
            _ when inner == typeof(Anchor) => """a component id, such as "cache", a part, such as "cache#2", or a place""",
            _ when inner == typeof(Palette) => "a colour name",
            _ when inner == typeof(StrokePoint) => """a point, { "x": 100, "y": 50, "pressure": 0.5 } with pressure optional""",
            _ when inner.IsEnum => $"one of {string.Join(", ", Enum.GetNames(inner).Select(name => name.ToLowerInvariant()))}",
            _ when record is not null => record,
            _ => inner.Name,
        };
    }

    // An example written on one line the way the AI writes it: its name, then its id, then the rest, leaving out fields
    // without a value at every depth, such as a stroke point's missing pressure.
    private static string Written(string key, string name, JsonElement example)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using var writer = new Utf8JsonWriter(buffer);

        static void Copy(JsonElement value, Utf8JsonWriter writer)
        {
            if (value.ValueKind == JsonValueKind.Array)
            {
                writer.WriteStartArray();

                foreach (var each in value.EnumerateArray())
                    Copy(each, writer);

                writer.WriteEndArray();
                return;
            }

            if (value.ValueKind != JsonValueKind.Object)
            {
                value.WriteTo(writer);
                return;
            }

            writer.WriteStartObject();

            foreach (var property in value.EnumerateObject().Where(property => property.Value.ValueKind != JsonValueKind.Null))
            {
                writer.WritePropertyName(property.Name);
                Copy(property.Value, writer);
            }

            writer.WriteEndObject();
        }

        writer.WriteStartObject();
        writer.WriteString(key, name);

        foreach (var property in example.EnumerateObject().Where(property => property.Value.ValueKind != JsonValueKind.Null).OrderBy(property => property.Name == "id" ? 0 : 1))
        {
            writer.WritePropertyName(property.Name);
            Copy(property.Value, writer);
        }

        writer.WriteEndObject();
        writer.Flush();

        return Encoding.UTF8.GetString(buffer.WrittenSpan);
    }
}
