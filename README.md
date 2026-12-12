# AstraVisual

AstraVisual plays a board: a canvas of components, such as text, code, tables and diagrams, that a lesson walks through one state at a time. A board is plain JSON. The library checks it, plays it in Blazor and lets an AI write it through an MCP server.

A board is not a slideshow. It is a graph of states. The reader presses Next, clicks or answers a small question, and the board reacts by running actions or moving to another state.

## What it gives you

- **A player.** The `Player` component draws a board and its Previous and Next buttons, and moves between states.
- **A checker and a linter.** `BoardChecker` lists every problem at its JSON path, written as a fix. `BoardLinter` warns about what passes the check but looks wrong, such as two boxes that overlap or a state the reader can never reach.
- **Pieces you can add.** Components, step actions, effects and events are registered by the app, so a board can only use what the app knows. The common ones ship in `AstraVisual.Common`.
- **An MCP server.** `AstraVisual.Mcp` gives an AI tools to read the guide, list, read, outline, check, lint and save boards, and to add, change and remove components and states.

## A board

```json
{
  "title": "Why sort first",
  "canvas": { "width": 1400, "height": 840 },
  "components": [
    { "type": "text", "id": "heading", "at": { "x": 60, "y": 20 }, "size": { "width": 900, "height": 50 }, "text": "Sort before you search", "scale": "large", "align": "left" },
    { "type": "note", "id": "goal", "at": { "x": 60, "y": 120 }, "size": { "width": 300, "height": 100 }, "text": "Binary search needs a sorted list.", "colour": "yellow" }
  ],
  "states": [
    {
      "title": "The problem",
      "notes": "Start with the question.",
      "camera": [ "heading", "goal" ],
      "actions": [
        { "do": "highlight", "components": [ "goal" ] }
      ]
    }
  ]
}
```

A state has a title, notes for the reader, a camera that says which components to show, and actions that run when the state starts. A state can also hold handlers that listen for events, and other states. The AI that writes the board decides how it reacts. The library never scores an answer or keeps it between visits.

## Use it in an app

The projects are not published as packages. Reference the ones you need from your own solution.

| Project | What it is |
|---|---|
| `AstraVisual` | The core: board format, checker, linter, registration, layout and views. |
| `AstraVisual.Canvas` | The drawing surface, with a pen and sticky notes for the reader. |
| `AstraVisual.Common` | The `Player` and the general pieces, registered by `AddCommonPieces()`. |
| `AstraVisual.Flow` | Flow pieces. It has no code yet. |
| `AstraVisual.Generators` | A source generator used by `AstraVisual.Common`. |
| `AstraVisual.Mcp` | The MCP tools and the `IBoardStore` your app implements to say where boards live. |

Register the library in `Program.cs`:

```csharp
builder.Services.AddAstraVisual();
builder.Services.AddCommonPieces();
```

Show a board:

```razor
<Player Spec="board" @bind-State="state" Fill />
```

Add an MCP server over HTTP:

```csharp
builder.Services.AddSingleton<IBoardStore, MyBoardStore>();
builder.Services.AddMcpServer().WithHttpTransport().WithAstraVisualTools();
app.MapMcp("/mcp");
```

You can add your own components, step actions, effects and events with `AddComponent`, `AddStepAction`, `AddEffect` and `AddEvent`. The sample shows how, with one folder per piece.

## Run the sample

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Node.js. The first build runs `npm install` and bundles the TypeScript by itself.

```
dotnet run --project samples/AstraVisual.Sample
```

It listens on http://localhost:5317.

- `/` or `/app` is the Studio, where you edit a live board.
- `/lessons` lists lesson pages that each play a board.
- `/json` shows a board's JSON.
- `/mcp` is an MCP server, so an AI can change the live board while you watch. Add it to Claude Code with `claude mcp add --transport http astravisual http://localhost:5317/mcp`.

Run the tests with `dotnet test`.

## Design notes

The decisions behind events are written down in [docs](docs):

- [EVENTS.md](docs/EVENTS.md): how a board becomes a graph of states and events.
- [Events in an app](docs/Events%20in%20an%20app.md): what an app writes to add its own event, seen from the app.
- [FirstMatch vs EveryMatch](docs/FirstMatch%20vs%20EveryMatch.md): why every handler that fits an event runs.
- [Explaining jumps](docs/explaining%20jumps.md): why a jump shows the lesson as written.
- [JSON name reason](docs/JSON%20name%20reason.md): why `steps` became `states`.

## Status

AstraVisual is being built toward replacing the visuals in Pace, and its shape can still change. The core is built to run trimmed and under Native AOT.

## License

MIT. See [LICENSE](LICENSE).
