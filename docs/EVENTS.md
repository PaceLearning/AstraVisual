# Events

The design that turns an AstraVisual board from a slideshow into a small machine the reader takes part in. A board
becomes a graph of states joined by events: the reader clicks, answers, or presses Next, a piece raises an event,
and the board reacts by running actions or moving to another state. It is written for the implementer, who builds
from it, and for the owner, who decides the open questions at the end.

It builds on the `library` branch: kept effects, `after`, `hold`, `side`, `Hidden`, `MoveTo`, the line effects and
part anchors are assumed to exist.

## Principles

- **Tiny questions, not quizzes.** Events let a lesson ask something small and react to it: click the block the app
  asks first, pick one of two answers, and the board shows why. They are not a quiz engine: the library does not
  score, grade or keep a reader's answers between visits.

- **The library knows events and states, never values.** It routes events, moves between states and replays what
  happened. What an answer means, whether it is right, and any score or variable belong to the app that registers
  the events. Pace's variables and conditions become one app's events and matchers, not library concepts.
- **The AI writes the behaviour.** Which event leads where, and what happens when it does, is board JSON, checked
  before anything plays, so the AI that writes the lesson decides how it reacts.
- **Everything is data the checker can read.** No expressions, no scripts. Every event name, state id, action id and
  match is checked at its JSON path with a message written as a fix.
- **What the reader sees is worked out, not remembered.** At any moment the board's picture is a function of the
  path taken, the events raised along it and the time since each one. Back, a jump and a reload all give the same
  picture as playing there.
- **A plain list is already a graph.** A list of states with no handlers plays like a slideshow: each one leads to
  the next when the reader presses Next. The JSON field is renamed from `steps` to `states` with no alias, since
  nobody uses the library yet (see [JSON name reason](JSON%20name%20reason.md)).

## The words

| Word | Meaning |
|---|---|
| State | What was a step: an id, a camera, actions, handlers, and optionally child states. Exactly one state is current, with its parents. |
| Event | Something that happened while a state was current: the reader pressed Next, clicked a component, answered a question, an action finished. A plain record, raised by the board or by a piece. |
| Handler | An entry in a state's `on` list: when this event, from this source, matching this, run these actions and maybe go to another state. |
| Entry actions | A state's `actions`: they start when the state is entered, as step actions do today. |
| Path | The states the reader has entered, in order, with the events raised in each. Back walks it backwards. |

## A complete example

```json
{
  "title": "Where does the app look first?",
  "components": [
    { "type": "card", "id": "app", "at": { "x": 60, "y": 220 }, "label": "App" },
    { "type": "card", "id": "cache", "at": { "x": 500, "y": 220 }, "label": "Cache" },
    { "type": "card", "id": "database", "at": { "x": 940, "y": 220 }, "label": "Database" },
    { "type": "arrow", "id": "toCache", "from": "app", "to": "cache" },
    { "type": "arrow", "id": "toDatabase", "from": "cache", "to": "database" }
  ],
  "on": [
    { "event": "clicked", "from": "database", "go": "about-disks" }
  ],
  "states": [
    { "id": "ask", "camera": ["app", "cache", "database"], "wait": true,
      "actions": [
        { "do": "popup", "at": "app", "text": "The app needs order 42. Click the block it asks first." }
      ],
      "on": [
        { "event": "clicked", "from": "cache", "go": "cache-first" },
        { "event": "clicked", "from": "app", "do": [ { "do": "shake", "components": ["app"] } ] }
      ] },

    { "id": "cache-first", "camera": ["app", "cache"],
      "actions": [
        { "do": "flow", "id": "ask-cache", "line": "toCache" },
        { "do": "popup", "at": "cache", "text": "Right: memory answers first.", "after": 600 }
      ] },

    { "id": "miss", "camera": ["cache"], "wait": true,
      "actions": [
        { "do": "choose", "id": "q", "at": "cache", "text": "The cache has no copy. What should it do?",
          "options": ["Ask the database", "Ask again later"] }
      ],
      "on": [
        { "event": "answered", "from": "q", "match": { "is": "Ask again later" },
          "do": [ { "do": "shake", "id": "no", "components": ["cache"] } ] },
        { "event": "done", "from": "no", "go": "miss" },
        { "event": "answered", "from": "q", "match": { "isNot": "Ask again later" }, "go": "load" }
      ] },

    { "id": "load", "camera": ["cache", "database"],
      "actions": [ { "do": "flow", "line": "toDatabase" } ] },

    { "id": "about-disks", "title": "A detour", "camera": ["database"],
      "states": [
        { "id": "disk-1", "actions": [ { "do": "popup", "at": "database", "text": "A disk read takes about 5 ms." } ] },
        { "id": "disk-2", "actions": [ { "do": "popup", "at": "database", "text": "Memory takes about 0.0001 ms." } ],
          "on": [ { "event": "next", "go": "back" } ] }
      ] }
  ]
}
```

What the reader gets:

- At `ask`, Next is held. A click on the app shakes it; a click on the cache goes to `cache-first`. A click on the
  database is heard by the board's `on`, which opens the detour.
- `cache-first` has no handlers, so Next goes to the following state, `miss`.
- At `miss`, "Ask again later" shakes the cache; when the shake is done the board enters `miss` again. The second
  `answered` handler has no match, so it hears every answer, "Ask again later" included; it is written with a match
  of its own in a real board (`"match": { "isNot": "Ask again later" }`), because every handler that fits an event
  runs (see "Every match runs").
- `load` is followed by `about-disks` in the list, so Next from `load` enters the detour too. A board that wants the
  detour reachable only by the click puts it last and gives `load` a handler for `next` with `go: "end"`.
- Entering `about-disks` enters its first child, `disk-1`. Its camera holds for both children. `disk-2` handles
  `next` with `go: "back"`, which returns to the state the reader was in before the detour.

## States

A state has the fields a step has today, plus four:

| Field | Type | Meaning |
|---|---|---|
| `id` | text | The state's name, unique across the whole board including nested states. Required once a board uses `on`, `go` or nesting; a plain list may leave it out, and such a state is named by its position for tools and messages. |
| `title`, `notes`, `camera`, `actions`, `hold` | as today | Unchanged. |
| `on` | list of handlers | What this state does when an event is raised while it, or a child of it, is current. |
| `states` | list of states | Child states. Entering this state enters its first child. |
| `wait` | true or false | Next is held: pressing it raises nothing until a handler goes somewhere. Left out, Next works. |

The board gains `states`, the top level list, which replaces `steps`, and `on`, handlers heard on every state.
`steps` is removed from the JSON entirely: nothing reads it and no message mentions it.

### Nesting

- A parent is never current on its own: entering it enters its first child, and leaving the last child leaves it.
- A parent's `camera` applies while a child has none of its own. A child's camera replaces it.
- A parent's entry actions start when the parent is entered and last until it is left, so a parent is the natural
  way to keep an effect across a group of states. `keep` still works for a flat list.
- A parent's handlers hear events raised in any of its children (see "Bubbling").
- Nesting depth is at most 4, so a board stays readable and the guide can say so.

### Order is the default graph

With no handler for `next`, pressing Next goes to the state after the current one: the next sibling, or when the
current state is the last child, the state after its parent, and so on up. After the last state of the board, Next
does nothing. A list of states with no `on` therefore plays exactly as steps do today.

## Events

An event is a record deriving from `BoardEvent`. The board sets its source (the id of the action or component that
raised it) and the time it was raised; the app's own fields are the rest.

```csharp
public abstract record BoardEvent
{
    /// <summary>The id of the action or component that raised the event, or null when the board raised it for itself.</summary>
    public string? Source { get; init; }
}
```

### Built in events

| Event | Raised when | `from` names | Match fields |
|---|---|---|---|
| `next` | The reader presses Next, or a `hold` runs out. | nothing | none |
| `entered` | A state is entered (the state itself and each parent being entered). | a state id | none |
| `clicked` | The reader clicks a component, or a part of one, and the current state, a parent of it or the board has a handler for `clicked` that could fit it. Elsewhere a click selects, as today. | a component id or `id#part` | none |
| `done` | An action finishes (see "Done"). | an action id | none |

Back is not an event: it always walks the path, so the reader can never be trapped, and it is the same on every
board.

### App events

An app registers its events with a name and an optional match. A match is a record the app owns that implements
`IEventMatch<TEvent>`: its properties are the fields a board may write under `match`, and its `Fits` says whether a
raised event fits them. It is read, checked and described like any spec. The library reads a handler's `match` into
the record and calls `Fits`; it never looks at the fields itself. It is an interface, not a base record, because it
carries no data, and so an app's match can be a record or a class and keep its base for its own use.

```csharp
/// <summary>
/// What a handler listens for, written by the board under match. An app implements it once per event.
/// </summary>
public interface IEventMatch<in TEvent> where TEvent : BoardEvent
{
    /// <summary>Whether a raised event fits this match.</summary>
    bool Fits(TEvent raised);
}
```

```csharp
public sealed record Answered(string Value) : BoardEvent;

public sealed record AnsweredMatch : IEventMatch<Answered>
{
    public string? Is { get; init; }
    public string? IsNot { get; init; }

    public bool Fits(Answered answered) =>
        (Is is null || Is == answered.Value) && (IsNot is null || IsNot != answered.Value);
}

services.AddEvent<Answered, AnsweredMatch>("answered", SampleJson.Default.AnsweredMatch,
    validator: new AnsweredMatchValidator(),
    descriptor: new AnsweredDescriptor());

services.AddEvent<Written>("written", descriptor: new WrittenDescriptor());   // no match
```

### Who raises what

A piece declares the events its view raises, so the guide can tell the AI and the checker can catch a handler
listening for something that never comes:

```csharp
services.AddStepAction<ChooseSpec, ChooseView>("choose", ..., raises: [typeof(Answered)]);
services.AddComponent<QuizSpec, QuizView>("quiz", ..., raises: [typeof(Answered)]);
```

A view raises through its base class: `Raise(new Answered(option))`. The board fills in `Source` with the view's
action or component id.

## Handlers

```json
{ "event": "answered", "from": "q", "match": { "is": "Ask again later" }, "after": 300,
  "do": [ { "do": "shake", "components": ["cache"] } ], "go": "miss" }
```

| Field | Type | Meaning |
|---|---|---|
| `event` | text | A registered event name, built in or the app's. |
| `from` | text | Optional. Only events raised by this action, component, part or state. |
| `match` | the event's match | Optional. Only events the match's `Fits` accepts. Refused for events with no match. |
| `do` | list of step actions | Optional. Actions started when the handler fires. Their own `after` counts from that moment. |
| `go` | text | Optional. Where to go after the handler fires: a state id, `next`, `back` or `end`. |
| `after` | milliseconds | Optional. How long after the event the `go` happens, so a reaction can play before the board moves. |

A handler with neither `do` nor `go` is refused.

### Every match runs

An event is fire and forget: the piece that raised it does not know or care who listens. When it is raised, every
handler whose `event`, `from` and `match` fit fires, wherever it is written: in the current state, in each of its
parents, and in the board's own `on`. Each one's `do` actions start. The other way, where only the first handler that
fits fires, was weighed and set aside; [FirstMatch vs EveryMatch](FirstMatch%20vs%20EveryMatch.md) explains both.

The board can only go one place, so of the fitting handlers that have a `go`, the nearest one wins: the current
state's before a parent's, a parent's before the board's, and within one list the one written first. The other
`go`s are dropped, and the linter warns when two handlers with a `go` can fit the same event.

A `next` with no fitting handler that has a `go` takes the default order, even when handlers without a `go` heard it.

### Going somewhere

- A state id: leave the current state (and every parent the target is not inside), enter the target (and every
  parent of it not already entered, then its first child if it has children).
- `next`: the default order, as if nothing handled Next.
- `back`: return to the state the path was in before the current one, exactly as the Back button does.
- `end`: the board stops; Next does nothing and the last picture stays.

Effects started by a handler's `do` belong to the state that was current, so they end when it is left, unless the
action says `keep`.

## Done

Every action can finish, and when it does the board raises `done` with the action's id as its source. A handler for
`done` from an action is how the AI writes "and then".

| Kind of action | Done when |
|---|---|
| An effect that plays once (shake, bounce, pulse, appear, blink) | Its animation ends. |
| An effect that arrives somewhere (count, fill, type, move, retarget) | It has arrived. |
| An effect that lasts (highlight, glow, hidden, dashed, flowing) | As soon as it is on. |
| A view (popup, caption) | As soon as it is shown, or when its own animation (typing) ends. |
| A question (choose, write) | When it is answered. |

The library cannot know when an app's animation ends, so a view says so: `EffectsView` gets a `Done(effect)` call
that views make when their animation ends, and `Fx` calls it on `animationend`. A registration says whether its view
reports done (`reportsDone: true`); for one that does not, the board raises `done` the moment the action starts, so a
chain never hangs, and the linter warns that the chain will not wait.

## Replay and the path

The board keeps the path: each state entered, and the events raised in it with the time since the state was entered.
The picture at any moment is worked out from that alone:

1. Kept effects from earlier states on the path, folded in order as `FindEffects` does today, but over the path
   instead of the list.
2. The entry actions of the current state and of each parent, each started at its `after`.
3. For each event in the log, the actions its handler started, each at the event's time plus its `after`.

Back drops the last state from the path with its events. A jump to a state (the Studio's state picker, the MCP's
`play_state`) and a reload at a state build the path the default order gives to it, with no events, so a jump shows
the lesson as written and no reactions to earlier answers ([explaining jumps](explaining%20jumps.md)).

## App state

The library keeps no values, but an app often needs some: a score, how many tries, what was answered first. It can
register a fold over the path's events, and the board works the state out again on every Back and jump:

```csharp
services.AddBoardState<Tries>(start: new Tries(0), apply: (tries, raised) => raised is Answered { Value: "Ask again later" } ? tries with { Count = tries.Count + 1 } : tries);
```

A match may then implement `IEventMatch<TEvent, TState>`, whose `Fits` also takes the state, so an app can offer
matches such as `{ "triesAtLeast": 2 }`:

```csharp
public sealed record AnsweredMatch : IEventMatch<Answered, Tries>
{
    public int? TriesAtLeast { get; init; }

    public bool Fits(Answered answered, Tries tries) => TriesAtLeast is null || tries.Count >= TriesAtLeast;
}
```

A host can also listen to everything with `Board.Raised` (an `EventCallback<BoardEvent>`) to save progress, log
answers or call its own backend.

## Checking

The board check gains:

- State ids are unique across all nesting, and nesting is at most 4 deep.
- Every `go` names a state that exists, or `next`, `back` or `end`.
- Every handler's `event` is registered.
- Every `from` names an action id, component, part or state that exists, and for an action or component, one whose
  registration raises that event (built in events excepted).
- A `match` is read as the event's match record and checked with its validator, with problems at the handler's path.
- Action ids are unique within the board.

The linter gains warnings for:

- A state no path reaches: not in the default order from the start, and no `go` names it or a parent of it.
- A `wait` state where no handler with a `go` could fire.
- A loop with nothing for the reader to do: `go` and `hold` cycles where every state is passed without waiting.
- Two handlers with a `go` that can fit the same event, since only the nearest one moves the board.
- A `done` chain on an action whose view does not report done.

## The guide and the MCP tools

- The guide gains a "States and events" section: the graph rules, the handler fields, the built in events, and every
  registered app event with its match fields. Each piece's entry lists the events it raises.
- `get_outline` describes the graph in words: each state's handlers as "on answered from q is Ask again later: shake
  cache, then go miss".
- The step tools take a state id instead of a position: `add_state` (with an optional parent and position),
  `update_state`, `remove_state`, `move_state`, and `add_handler` / `remove_handler`.
- The sample's `play_step` becomes `play_state`.

## Changes to what exists

| Today | With events |
|---|---|
| `StepSpec`, `BoardSpec.Steps` | `StateSpec`, `BoardSpec.States`; `steps` is no longer read at all. The sample's demo board, its lesson pages and `Data.json` are rewritten. |
| `Board.Step` (an index), `StepChanged` | `Board.State` (an id) and `Board.Path`, `StateChanged`. |
| `hold` on a step | Unchanged in JSON; implemented as a `next` raised after the hold. |
| `after` on an action | Counts from whatever started the action: entering the state, or the handler that fired. |
| `keep` | Unchanged, folded over the path. |
| `StepActionCatalog.FindEffects(board, step, elapsed)` | Takes the path and the event log. |
| The Studio's step pill | Shows the current state's title and its place in the graph; Back and Next as now. |

## Build order

1. The model: `StateSpec` with `id`, `on`, `states`, `wait`; `HandlerSpec`; `BoardEvent`; the board's `on`; `steps`
   renamed to `states`; the writer, copier, deleter and outline updated.
2. Registration: `AddEvent` with `IEventMatch` records, `raises:` and `reportsDone:` on pieces, action `id` on the base spec.
3. Checking and the guide section.
4. The player in `Board.razor`: the path, the event log, bubbling, `go`, the built in events, `Raise` on views, and
   the picture worked out from the path. A click raising `clicked` where a handler could hear it.
5. Done: `Done(effect)` in `EffectsView`, `Fx` on `animationend`, the board raising `done`.
6. App state: `AddBoardState`, `IEventMatch<TEvent, TState>`, `Board.Raised`.
7. The linter and the MCP tools.
8. In the sample: `answered` and `written` events, the `choose` and `write` actions, `reportsDone` on the effects,
   the Studio's state picker, and a branching demo board.

## Decisions

| Question | Decided | Why |
|---|---|---|
| When several handlers fit one event | Every match runs; the nearest `go` moves the board | Events are fire and forget, and reactions can be written apart. See [FirstMatch vs EveryMatch](FirstMatch%20vs%20EveryMatch.md). |
| The name in JSON | `states`, and `steps` is removed | Nobody uses the library yet, so there is nothing to keep working. See [JSON name reason](JSON%20name%20reason.md). |
| When a click raises `clicked` | Only where a handler could hear it | A click elsewhere selects, as today, so reading and drawing do not fight and no toolbar switch is needed. |
| What a jump or reload shows | The lesson as written, with no events replayed | Events are for tiny questions, not quizzes, so nothing about a reader's answers is kept. See [explaining jumps](explaining%20jumps.md). |
| How a handler's `match` is checked | The app's match record implements `IEventMatch<TEvent>` and says itself whether an event fits | The rule sits next to the fields it reads, registration needs no lambda, and the library still never looks at values. An interface, since it carries no data and leaves the app's base type free. |
