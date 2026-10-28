# AstraVisual brief for the research and build agents

AstraVisual is a Blazor library for hand drawn boards (Excalidraw look) that an AI writes as JSON and that a person
can also draw on. A board has components (boxes, lines, pen strokes) and steps that play like slides: each step moves
a camera onto some components and runs step actions, which show a view beside a component or apply an effect to it.
A teacher's AI reads a guide generated from every registered piece and writes boards through MCP tools.

Repository: `C:\Users\Overlord\OneDrive\Desktop\Projects\PaceLearning\Projects\AstraVisual`

- `src/AstraVisual` the core: specs, reading, validation, registration, the guide. Do not change it.
- `src/AstraVisual.Canvas` the `Board` component and its TypeScript canvas (outlines, lines, strokes, camera).
- `samples/AstraVisual.Sample` the sample app. Every piece lives here. This is where you work.

## The board JSON

```json
{
  "title": "...", "canvas": { "width": 1200, "height": 600 },
  "components": [ { "type": "card", "id": "cache", "at": { "x": 520, "y": 300 }, "size": { "width": 200, "height": 110 }, "colour": "blue", "label": "Cache" } ],
  "steps": [ { "title": "Ask the cache", "notes": "...", "camera": ["app", "cache"], "actions": [ { "do": "highlight", "components": ["cache"] }, { "do": "popup", "at": "cache", "text": "..." } ] } ]
}
```

Every component has `id`, optional `at` (top left), `size`, `colour` (one of ink, gray, red, orange, yellow, green,
teal, blue, violet, pink). A line component has `from` and `to` anchors instead of `at`: an anchor is a component id or
a place `{ "x": 40, "y": 40 }`. Units are board units, x across, y down. A step's `camera` lists the ids it frames; the
rest fade back. A step's actions run while the step plays, in order.

## What exists today

Components (type name, fields): card (label, detail), note (text, closed), text (text, scale: small/medium/large/huge,
align), circle (label, detail; ellipse outline), diamond (label; diamond outline), tag (text), frame (label; a box
around other components), callout (kind: info/tip/warning/danger/question, text), quote (text, author), key (keys such
as Ctrl+S), person (name, role; stick figure), database (label, detail; cylinder), icon (icon: server, cloud, laptop,
phone, globe, lock, key, gear, mail, user, users, file, folder, clock, bolt, heart, star, check, cross, warning,
question, bulb, search, shield, rocket, cart, coin, chat, bell, code, home, fire; label), image (url, caption, fit),
sticker (emoji), window (kind: browser/phone/terminal, title, body), code (code, language, title; numbered lines),
list (title, items, numbered), table (columns, rows), stack (layers, label), array (items, direction, label), bars
(labels, values, max, title), counter (value, unit, label), progress (value 0 to 100, label), arrow (from, to, label,
via), line (same, no heads), link (same, heads both ends), stroke (points; a pen mark).

Step actions with a view beside a component: popup (at, text; right), caption (at, text; below), banner (at, text;
above, big), point (at, text; a hand pointing from the left), number (at, value; a numbered circle on the left).

Step actions that apply an effect: highlight (components) applies Emphasize (the board draws the outline in the accent
colour, thicker); pulse, shake, bounce, appear, blink, strike (red cross-out), spin (icons and stickers only), type
(typewriter, text/code/quote/callout/window only), mark (components, kind: check/cross/question/star/warning), glow
(components, colour), count (component, value; counters only), fill (component, value; progress only), pick (component,
positions counting from 1; picks lines of code, items of a list, layers of a stack, cells of an array, rows of a table,
bars of a chart).

A board is checked before it is shown: ids unique, every referenced id present, every effect applied only to a
component whose view reacts to it, each piece's own rules (lengths, ranges).

## Round one results and the subject pieces (read before round two)

Round one researched each subject, built pieces and wrote one lesson page per subject (`/lessons/chemistry`,
`/lessons/biology`, `/lessons/programming`). Read `research/<subject>/Findings.md` (the zero to hero path and the first
lesson), `research/<subject>/Built.md` (every piece built, its fields, effects and an example) and
`research/<subject>/Limitations.md` (what could not be done, with a builder's section at the end), and
`research/Lessons.md` (how the pages were made and the workarounds). The pieces built in round one, all registered:

- Chemistry: equation (+ balance action), molecule, atom (reacts to count), particles (+ heat action), profile
  (+ catalyse action).
- Biology: cell, crowd (the particles request; reacts to count and move), membrane, dna (+ unzip action), punnett,
  population (+ shift action).
- Programming: vars (+ set action), calls (+ frames action), chain, tree, and pointer, print actions; array reacts to
  set and pointer, window reacts to print.
- Shared: move (slides a component along a path while a step plays) and hide.

## What changed in the core since round one

The core gained layout and quality tools, not new drawing or step abilities:

- `BoardGeometry` (in `src/AstraVisual/Layout/`): `Measure(board)` gives every drawn component's box the way the board
  draws it, and `FindSpace(layout, size, near)` gives a free top left corner for a new box, 40 units clear of everything.
- `BoardLinter` (in `src/AstraVisual/Validation/`): `Lint(board)` returns warnings as sentences for boxes that overlap,
  components past the canvas, a line that runs through a box it does not join, a line label on a box, a step without a
  title, and a step with actions but no camera. Both are registered services an app can inject.
- Two MCP tools for the AI: `find_space` and `lint_board`. The guide now tells the AI to find space before adding a box
  and to lint after changing a board.

Everything in "Known limits" below still holds: effects are still per step, nothing moves on the canvas, lines are still
straight or bent once, there is still no timeline inside a step.

## How a piece is built (the conventions the builder follows)

Folder per piece: `samples/AstraVisual.Sample/Specs/Components/<Name>/` or `Specs/Actions/<Name>/`. Effects go in
`Specs/Effects/<Name>.cs`. Shared bases in `Specs/Shared/`. Read a few existing folders first, for example
`Components/Counter`, `Components/Icon`, `Components/Stack`, `Actions/Caption`, `Actions/Pick`, `Shared/EffectsView.cs`,
`Shared/EditableView.cs`, `Shared/Fx.razor`, `Specs/SampleSpecs.cs`, `Specs/SampleJson.cs`.

A component is:

- `<Name>Spec.cs`: `public sealed record <Name>Spec : ComponentSpec` with `required` fields, a `public static readonly Size DefaultSize`.
  Enums get `[JsonConverter(typeof(LowercaseEnumConverter<TEnum>))]` and are read as lowercase names.
- `<Name>SpecValidator.cs`: FluentValidation `AbstractValidator<TSpec>` with messages written as fixes.
- `<Name>SpecDescriptor.cs`: `SpecDescriptor<TSpec>` with `Describe(...)`, `Field(x => x.F, "...")`, `Example(new ...)`. This text is what the AI reads, so say sizes, limits and which effects apply.
- `<Name>View.razor` + `.razor.css` (scoped CSS): `@inherits EffectsView<TSpec>` wraps its markup in `<Fx Effects="Effects" Run="Run">` so pulse, shake, bounce, appear, blink, strike, mark and glow work for free. Override `Written`/`Rewritten` for double-click editing. Implement `IReactsToEffect<T>` for extra effects and read them with `IsEffectActive<T>()` / `ActiveEffect<T>()`; `OnEffect(T)` runs once when the effect starts (good for starting a `Typing` or `Tween` helper from `Shared`).
- Registration: one line in `Specs/SampleSpecs.cs` (`services.AddComponent<TSpec, TView>("name", SampleJson.Default.TSpec, TSpec.DefaultSize, validator, outline: Outline.None/Rectangle/Ellipse/Diamond, descriptor: ...)`) and one `[JsonSerializable(typeof(TSpec))]` in `Specs/SampleJson.cs`.

A step action is a `StepActionSpec` record plus a descriptor, and either a view (`StepActionView<TSpec>` placed with a
`SpecPlace` on one side of its anchor) or effects (`ComponentsEffect<TSpec>` / `ComponentEffect<TSpec>` with
`ComponentsReferences` / `ComponentReferences` and `ComponentsValidator`, all in `Shared`). A new effect is a
`public sealed record X(...) : Effect` plus `services.AddEffect<X>()`.

Views are HTML inside a box the board positions; the board draws the hand drawn outline on a canvas under the box.
Views can use SVG, CSS animations, CSS variables from `src/AstraVisual/wwwroot/astra-visual.css` (`--av-fg`,
`--av-muted`, `--av-paper`, `--av-surface`, `--av-accent`, `--av-accent-soft`, `--av-hand`, `--av-sans`, `--av-mono`,
`--av-palette-<colour>`, `--av-palette-<colour>-fill`, `--av-sticky-shadow`), and must look right in light and dark.
The app is Blazor Server, so a view can run timers in C# and call `InvokeAsync(StateHasChanged)`.

## Known limits of the library (the core is not to be changed in this round)

- The outline is drawn on the canvas by the board; a view cannot change its own outline's shape, colour or dashing.
  Only Emphasize changes the outline (accent, thicker). Pieces that need their own shape use `Outline.None` and draw it in SVG.
- A component's place and size are fixed per board; a step cannot move or resize a component in the spec. A view can
  still move itself visually with a CSS transform while an effect is on (for example an effect carrying a target point:
  `translate: (target.x - Spec.At.x)px ...` with a transition), which works best for `Outline.None` pieces since the
  canvas outline stays put. Lines anchored on it do not follow a visual move.
- Lines are drawn by the canvas: straight or bent through one `via` point, solid, with a plain arrowhead. No dashes,
  no curves through several points, no animated flow along a line, no label at an end.
- Strokes are one thickness and colour per registration.
- Effects are per step. There is no timeline inside a step (no "after 2 seconds"), no sequencing between actions,
  and no looping of steps; the person presses next. A view can animate on its own with CSS or a timer while its step plays.
- A step action's view goes on one fixed side of its anchor (right, left, above, below), stacked after earlier ones.
- Camera frames components; it cannot zoom to an arbitrary rectangle or follow a moving thing.
- No audio, no video, no 3D, no LaTeX (write formulas as plain text or SVG), no per-component z-order beyond list order.
- A component cannot contain other components (a frame is only drawn around them; nothing is grouped).
- The palette is fixed to ten named colours.

## Things every builder tripped over

- Razor keeps the `<text>` tag for itself, so an SVG text element written straight after `@if` or `@foreach` fails with
  RZ1023. Either wrap it in a `<g>` or emit it with `SvgText.At(x, y, "words", cls)` from `Specs/Shared/SvgText.cs`; the
  helper's markup carries no scoped style attribute, so style it with a `::deep` rule.
- The guide prints a nested record type by its C# name, so a field that is a list of small records must spell out each
  item's shape in its `Field(...)` text. Where two parallel lists read as well, prefer them.
- The checker cannot see inside a component: a `set` with an unknown name or a `pick` beyond the last part passes and
  draws nothing, so views ignore what they cannot place.

- Blazor compares `@key` values across every sibling, whatever the element name, so a `<g @key="n">` next to a
  `<circle @key="n">` is a duplicate key. In a browser that first shows up as "Attempting to return wrong pooled
  instance" when the step changes. Give each keyed family its own key shape, such as `@key="@("reading" + n)"`.
- A lesson page hands its whole board JSON to the Lesson component as a parameter, which the browser sends back when
  the circuit starts; the sample's hub accepts messages up to 1 MB for that (SignalR's default is 32 KB, and past it
  the circuit closes without a logged error). Keep a lesson's JSON well under that.
- `build/stepcheck` plays every step of every lesson page forward and back through Blazor's own renderer with no
  browser and reports render exceptions per step. Build it with `dotnet build build/stepcheck/StepCheck.csproj -o build/out/stepcheck`
  (a separate output, since the user's running app locks the sample's bin) and run `dotnet build/out/stepcheck/StepCheck.dll`,
  with page class names such as `Biology2` after it to play only those. `build/browsercheck/check.mjs` drives a page
  in headless Chrome through the DevTools protocol, pressing Next through every step and printing browser errors; it
  needs a running instance whose static assets work, such as a copy of the repo run with `dotnet run`.

## Writing rules for every file

- Plain prose, no em dashes, no emojis in code, comments, documents or messages.
- C#: no `else`; single statement bodies without braces; flat guard clauses; results returned rather than lists passed
  in and added to; XML doc comments on public members written as full sentences about what the thing is for.
- Razor `@code` blocks and CSS: sparse comments, only for a non obvious why.
- Build with `dotnet build samples/AstraVisual.Sample/AstraVisual.Sample.csproj -nologo -v q` from the repository root; warnings are errors.

## Where the outputs go

- Research: `research/<subject>/Findings.md`, `research/<subject>/Limitations.md`, `research/<subject>/Requests.md`
  (subject is `chemistry`, `biology` or `programming`).
- Built pieces: the sample's `Specs` folders, as above.
- Lesson pages: `samples/AstraVisual.Sample/Components/Pages/Lessons/<Subject>.razor` at route `/lessons/<subject>`.
