# Events in an app

What an app writes to use events, seen from the app's side only. The example is the sample adding one small
question: a `choose` action that shows two to four buttons beside a component and raises an `answered` event when the
reader presses one. Everything here follows the sample's conventions: one folder per piece, a spec, a validator, a
descriptor, a view, and one registration line.

## 1. The event

An event is a record: what happened. Next to it sits its match: what a handler listens for. The match's properties
are the fields a board may write under `match` (`Is` becomes `"is"`), and its `Fits` compares them with a raised
event. The library reads the board's `match` into the record and calls `Fits`, so it never looks at the answer
itself.

`Specs/Events/Answered/Answered.cs`

```csharp
namespace AstraVisual.Sample;

/// <summary>
/// Raised when the reader answers a question, with the answer they gave.
/// </summary>
/// <param name="Value">The answer, as the button or box showed it.</param>
public sealed record Answered(string Value) : BoardEvent;
```

`Specs/Events/Answered/AnsweredMatch.cs`

```csharp
namespace AstraVisual.Sample;

/// <summary>
/// Which answers a handler listens for.
/// </summary>
public sealed record AnsweredMatch : IEventMatch<Answered>
{
    /// <summary>Only this answer, or null for any.</summary>
    public string? Is { get; init; }

    /// <summary>Any answer but this one, or null to leave none out.</summary>
    public string? IsNot { get; init; }

    /// <inheritdoc />
    public bool Fits(Answered answered) =>
        (Is is null || Is == answered.Value) && (IsNot is null || IsNot != answered.Value);
}
```

`Specs/Events/Answered/AnsweredMatchValidator.cs`

```csharp
using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The match's own rules: it says one thing, not two that fight.
/// </summary>
public sealed class AnsweredMatchValidator : AbstractValidator<AnsweredMatch>
{
    /// <summary>Builds the match rules.</summary>
    public AnsweredMatchValidator()
    {
        RuleFor(match => match)
            .Must(match => match.Is is null || match.IsNot is null).WithMessage("Give is or isNot, not both.");
    }
}
```

`Specs/Events/Answered/AnsweredDescriptor.cs`

```csharp
namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI when answered is raised and what a handler can match.
/// </summary>
public sealed class AnsweredDescriptor : EventDescriptor<Answered, AnsweredMatch>
{
    /// <summary>Describes the event and its match.</summary>
    public AnsweredDescriptor()
    {
        Describe("Raised when the reader answers a question, such as a choose. Its source is the question's id.");
        Field(match => match.Is, "Only this answer, written exactly as the option, such as \"Ask the database\".");
        Field(match => match.IsNot, "Any answer but this one.");
    }
}
```

## 2. Registering the event

One line in `Specs/SampleSpecs.cs`, beside the effects. The comparison already lives in `AnsweredMatch.Fits`, so the
registration only names the pieces:

```csharp
services.AddEvent<Answered, AnsweredMatch>("answered", SampleJson.Default.AnsweredMatch,
    validator: new AnsweredMatchValidator(), descriptor: new AnsweredDescriptor());
```

and the match joins the JSON context in `Specs/SampleJson.cs`:

```csharp
[JsonSerializable(typeof(AnsweredMatch))]
```

## 3. The piece that raises it

The question is an ordinary step action with a view, like popup. The only new things are the `Raise` and `Done`
calls in the view and `raises:` and `reportsDone:` on its registration. When the question starts (entering a state,
or a handler's `do`) is up to the board JSON; where it shows is up to its place, as for every view.

`Specs/Actions/Choose/ChooseSpec.cs`

```csharp
namespace AstraVisual.Sample;

/// <summary>
/// A small question beside a component: a line of text and two to four buttons. Pressing one raises answered.
/// </summary>
public sealed record ChooseSpec : StepActionSpec
{
    /// <summary>The most a question grows to, in board units.</summary>
    public static readonly Size DefaultSize = new(260, 160);

    /// <summary>Where the question shows: beside a component, such as "cache".</summary>
    public required Anchor At { get; init; }

    /// <summary>The question. At most 120 characters.</summary>
    public required string Text { get; init; }

    /// <summary>The buttons, in order. Two to four, each at most 30 characters.</summary>
    public required IReadOnlyList<string> Options { get; init; }
}
```

The validator (`ChooseSpecValidator`) and the place (`ChooseSpecPlace`, to the right of `at`) are written exactly as
popup's are and have nothing to do with events: the place says where the view shows, whatever started it. The
descriptor is shown because its words tell the AI which event to listen for.

`Specs/Actions/Choose/ChooseSpecDescriptor.cs`

```csharp
namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a question is for and what it raises.
/// </summary>
public sealed class ChooseSpecDescriptor : SpecDescriptor<ChooseSpec>
{
    /// <summary>Describes the question and gives an example.</summary>
    public ChooseSpecDescriptor()
    {
        Describe("A small question beside a component, with two to four buttons. Give it an id and listen for answered from that id; the reader can answer once.");
        Field(choose => choose.At, "Where the question shows: beside a component, such as \"cache\".");
        Field(choose => choose.Text, "The question. At most 120 characters.");
        Field(choose => choose.Options, "The buttons, in order, two to four, each at most 30 characters. The answered event carries the pressed one's words.");
        Example(new ChooseSpec { At = new Anchor.OnComponent("cache"), Text = "The cache has no copy. What now?", Options = ["Ask the database", "Ask again later"] });
    }
}
```

`Specs/Actions/Choose/ChooseView.razor`

```razor
@namespace AstraVisual.Sample
@inherits StepActionView<ChooseSpec>

<div class="choose">
    <p>@Spec.Text</p>
    @foreach (var option in Spec.Options)
    {
        <button class="@(option == _chosen ? "chosen" : null)" disabled="@(_chosen is not null)" @onclick="() => Choose(option)">@option</button>
    }
</div>

@code {
    private string? _chosen;

    private async Task Choose(string option)
    {
        _chosen = option;
        await Raise(new Answered(option));
        await Done();
    }
}
```

`Raise` hands the event to the board, which fills in its source (the action's id) and runs every handler that fits.
`Done` tells the board the question has finished, so a handler can also listen for `done` from it.

The registration, in `Specs/SampleSpecs.cs`:

```csharp
services.AddStepAction<ChooseSpec, ChooseView>("choose", SampleJson.Default.ChooseSpec, ChooseSpec.DefaultSize, new ChooseSpecValidator(),
    place: new ChooseSpecPlace(), descriptor: new ChooseSpecDescriptor(), raises: [typeof(Answered)], reportsDone: true);
```

With that line the guide shows the AI, under choose, "raises: answered (match: is, isNot)", and the checker refuses a
handler that listens for `answered` from something that never raises it.

## 4. Reacting in the board

Most reactions are not code at all: the AI writes them as handlers in the board JSON (section 6). The app only
decides what events exist and which pieces raise them.

## 5. Reacting in the page

A host page that wants to know what the reader did listens to every event the board raises. The board has already
run its handlers; the page only hears about it.

`Components/Pages/Studio.razor`

```razor
<Board Spec="_board" Raised="Raised" />

@code {
    [Inject] private ILogger<Studio> Logger { get; init; } = default!;

    private void Raised(BoardEvent raised)
    {
        if (raised is not Answered answered)
            return;

        Logger.LogInformation("The reader answered {Value} to {Question}", answered.Value, answered.Source);
    }
}
```

Built in events reach the page the same way, so a page can also see `Clicked`, `Done` and `Next` if it wants to.

## 6. The board JSON

A tiny lesson: the reader clicks the block the app asks first, then answers one question about a cache miss. The
`clicked` event is built in, so the app wrote nothing for it; `answered` is the app's.

```json
{
  "title": "Where does the app look first?",
  "components": [
    { "type": "card", "id": "app", "at": { "x": 60, "y": 220 }, "label": "App" },
    { "type": "card", "id": "cache", "at": { "x": 500, "y": 220 }, "label": "Cache", "detail": "In memory" },
    { "type": "card", "id": "database", "at": { "x": 940, "y": 220 }, "label": "Database", "detail": "On disk" },
    { "type": "arrow", "id": "toCache", "from": "app", "to": "cache" },
    { "type": "arrow", "id": "toDatabase", "from": "cache", "to": "database" }
  ],
  "states": [
    {
      "id": "ask",
      "title": "Which first?",
      "camera": ["app", "cache", "database"],
      "wait": true,
      "actions": [
        { "do": "popup", "at": "app", "text": "The app needs order 42. Click the block it asks first." }
      ],
      "on": [
        { "event": "clicked", "from": "cache", "go": "right" },
        { "event": "clicked", "from": "database",
          "do": [
            { "do": "shake", "components": ["database"] },
            { "do": "popup", "at": "database", "text": "That works, but a disk is slow. Try again." }
          ] }
      ]
    },
    {
      "id": "right",
      "title": "Memory first",
      "camera": ["app", "cache"],
      "actions": [
        { "do": "highlight", "components": ["cache"] },
        { "do": "popup", "at": "cache", "text": "Right: memory answers in under a millisecond." }
      ]
    },
    {
      "id": "miss",
      "title": "A miss",
      "camera": ["cache", "database"],
      "wait": true,
      "actions": [
        { "do": "choose", "id": "q", "at": "cache", "text": "The cache has no copy of order 42. What now?",
          "options": ["Ask the database", "Ask again later"] }
      ],
      "on": [
        { "event": "answered", "from": "q", "match": { "is": "Ask again later" },
          "do": [
            { "do": "shake", "id": "no", "components": ["cache"] },
            { "do": "popup", "at": "cache", "text": "Asking again never fills a cache.", "after": 400 }
          ] },
        { "event": "done", "from": "no", "after": 1500, "go": "miss" },
        { "event": "answered", "from": "q", "match": { "is": "Ask the database" },
          "do": [ { "do": "glow", "components": ["database"], "colour": "green" } ],
          "after": 800, "go": "load" }
      ]
    },
    {
      "id": "load",
      "title": "Fill the cache",
      "camera": ["cache", "database"],
      "actions": [
        { "do": "popup", "at": "database", "text": "The database sends order 42, and the cache keeps a copy." }
      ]
    }
  ]
}
```

What happens:

- **ask** holds Next. A click on the database shakes it and says why; a click on the cache goes to **right**. A click
  on the app is not listened for, so it selects the card as usual.
- **right** has no handlers, so Next goes on to **miss**, the next state in the list.
- **miss** holds Next and shows the question. "Ask again later" shakes the cache and explains; when the shake is done
  and a moment has passed, the board enters **miss** again, so the question shows fresh. "Ask the database" lights
  the database green and, after a moment, goes to **load**.
- Every answer also reaches the page's `Raised`, which logs it.
