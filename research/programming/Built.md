# Programming pieces as built

Every piece below is registered in `samples/AstraVisual.Sample/Specs/Subjects/ProgrammingSpecs.cs` with its JSON
information in `Specs/Subjects/ProgrammingJson.cs`. The eighth request, `hide`, already existed (`Specs/Actions/Hide/`
with the `Hidden` effect handled by `Fx`), so it was not built again; every view that inherits `EffectsView` reacts
to it.

One change runs through all the pieces: wherever a request asked for a JSON object of string to string (the values
of a `set`, the `vars` of a frame), the field is a list of small `{ "name": ..., "value": ... }` records instead. The
guide the AI reads turns list types into words ("a list, each NamedValue") but would print a dictionary as
`IReadOnlyDictionary`2`, so lists read better there. The C# effects keep the shape the request asked for where it
helps the views (`SetValues` carries a dictionary).

A common helper, `Specs/Actions/Set/ShownValues.cs`, gives vars, array, chain and tree the same behaviour: it merges
every `set` of the step over the spec's values in order, remembers what the view last showed, and hands out a key per
part that changes each time that part's value changes, so the part's element is made again and its flash animation
runs again. Nothing flashes the first time a view shows. Two more helpers in `Specs/Actions/Pointer/` draw pointers:
`PointerBand` (HTML, for the array) and `PointerMarks` (SVG, for chain and tree), both over `PointerTracker`, which
merges every `pointer` of the step and keeps pointers that just left for 400 ms so they fade out.

## vars (component)

JSON name `vars`. Outline: Rectangle. Default size 260 by 160.

Fields:

- `items` (required): list of `{ "name": string, "value": string, "type": string? }`. At most 10, names unique,
  `name` at most 16 characters, `value` at most 24, `type` at most 12. A `value` of `""` shows a faint dash.
- `label` (optional): at most 40 characters.
- `colour`: the values and the flash use it; without one (or ink), the foreground.

Reacts to: everything `Fx` gives, `pick` (rows from 1 at the top, tinted in the accent soft colour with the name in
the accent), `set` (by variable name; a changed value swaps at once and its cell flashes over 600 ms). The type
column only appears when some item has a type. Emphasized: the header turns accent. Double-click editing rewrites the
items as `name = value` lines; a line without `=` is a name with no value, and the type of a name that was there
before is kept.

```json
{ "type": "vars", "id": "state", "at": { "x": 560, "y": 300 }, "size": { "width": 300, "height": 170 },
  "label": "locals", "colour": "orange",
  "items": [ { "name": "lo", "value": "" }, { "name": "hi", "value": "" }, { "name": "mid", "value": "" }, { "name": "target", "value": "23", "type": "int" } ] }
```

Differences from the request: none in behaviour.

## set (step action, applies SetValues)

JSON name `set`. Effect `SetValues(IReadOnlyDictionary<string, string> Values)` in `Specs/Effects/SetValues.cs`.

Fields:

- `component` (required): the id of a vars, array, chain or tree.
- `values` (required): list of `{ "name": string, "value": string }`. At least 1, at most 16, each value at most
  24 characters. For a vars the name is the variable's name; for an array or a chain it is the index shown under the
  cell, from 0, such as `"4"`; for a tree it is the node's level order position from 1. A name the component does not
  have is ignored.

Views that react: vars, array, chain, tree. Several `set` actions on one component in one step merge in order.

```json
{ "do": "set", "component": "state", "values": [ { "name": "lo", "value": "5" }, { "name": "hi", "value": "9" }, { "name": "mid", "value": "4" } ] }
```

```json
{ "do": "set", "component": "a", "values": [ { "name": "2", "value": "8" }, { "name": "3", "value": "5" } ] }
```

Differences from the request: `values` is a list of name and value records, not an object (see the top).

## pointer (step action, applies PointAt)

JSON name `pointer`. Effect `PointAt(IReadOnlyList<PointerAt> Pointers)` in `Specs/Effects/PointAt.cs`, with
`PointerAt { Name, Index, Colour? }` in `Specs/Actions/Pointer/PointerAt.cs` shared by the JSON and the effect.

Fields:

- `component` (required): the id of an array, chain or tree.
- `pointers` (required): list of `{ "name": string, "index": int, "colour": palette? }`. At least 1, at most 4,
  `name` 1 to 8 characters, `index` at least -1. For an array or a chain the index counts from 0, with -1 and the
  item count allowed (drawn half a cell outside the row at 60 percent opacity); for a tree it is a level order
  position from 1. Without a colour, the accent.

Views that react: array (a band of 24 units between the label and the cells, or a 64 unit band left of a column's
cells with the arrows pointing right), chain (a band of 24 viewBox units above the nodes), tree (the name and arrow
above the node). Two pointers on one index stack outward. A pointer shown last step at another index slides over
400 ms with an ease out; one not shown before fades in; one no longer listed fades out. Every `pointer` of the step
on the component is merged, the last of a repeated name winning. The array's default size grew to 320 by 110.

```json
{ "do": "pointer", "component": "a", "pointers": [ { "name": "lo", "index": 5 }, { "name": "mid", "index": 7, "colour": "violet" }, { "name": "hi", "index": 9 } ] }
```

Differences from the request: the band is always there (so the cells do not jump when pointers come and go), which
takes 24 units from every array's cells, including arrays on existing boards. An index with no part (a tree position
beyond the last node, or an array index past the count) draws nothing and the checker does not complain, since it
cannot see into the component.

## calls (component) with frames (step action, applies Frames)

JSON name `calls`. Outline: None. Default size 260 by 240. Effect `Frames(IReadOnlyList<CallFrame> Stack)` in
`Specs/Effects/Frames.cs`, with `CallFrame { Name, Vars?, Returns? }` in `Specs/Components/Calls/CallFrame.cs` shared
by the spec, the action and the effect, and `CallFrameValidator` shared by the component and the action.

Component fields:

- `frames` (optional): list of `{ "name": string, "vars": list of { "name", "value" }?, "returns": string? }`,
  bottom first. At most 8; `name` 1 to 24 characters; `vars` at most 4, each name 1 to 16 characters and value at
  most 16; `returns` at most 16. Without any, an empty stack.
- `label` (optional): at most 40 characters.
- `colour`: the top frame's colour.

Action fields: `component` (required, the calls id) and `frames` (required, the same shape, the whole stack during
the step, at most 8).

How it looks: a pile growing up from the bottom, each frame a box sketched in SVG (two wobbly paths), the name in the
hand font and the vars under it as `n = 4, acc = 1` in the mono font. The top frame fills in the colour's fill with
its name in the colour; lower frames are in the ink at 80 percent. A frame with `returns` wears a green tag on its
right edge reading `returns 6`. Frames beyond what was last shown slide down into place over 350 ms; frames that are
gone slide up and fade over 350 ms and stay in the markup until then. An empty stack shows the label and a faint
"empty". Frames past the box's height clip at the top.

Reacts to: everything `Fx` gives, `pick` (frames from 1 at the bottom, tinted in the accent soft colour), `frames`
(the last one of the step wins). Double-click editing rewrites the frames one per line as `name: a = 1, b = 2`, up to
8; a frame whose name stays at the same place keeps its `returns`.

```json
{ "type": "calls", "id": "stack", "at": { "x": 980, "y": 80 }, "size": { "width": 260, "height": 300 }, "label": "call stack", "colour": "teal",
  "frames": [ { "name": "main" } ] }
```

```json
{ "do": "frames", "component": "stack", "frames": [ { "name": "main" }, { "name": "factorial", "vars": [ { "name": "n", "value": "4" } ] }, { "name": "factorial", "vars": [ { "name": "n", "value": "3" } ] }, { "name": "factorial", "vars": [ { "name": "n", "value": "2" } ], "returns": "2" } ] }
```

Differences from the request: `vars` is a list of records, not an object; `frames` on the component is optional
rather than required. Pushed and popped frames are told apart by comparing names from the bottom: a frame whose name
stays at the same place is treated as the same frame, so changing only its vars or returns does not animate.

## chain (component)

JSON name `chain`. Outline: None. Default size 480 by 110.

Fields:

- `items` (required): list of strings, head first. At least 1, at most 8, each at most 12 characters.
- `label` (optional): at most 40 characters.
- `end` (optional): `null` or `none`; without one, `null`, which draws a small null tag after the last node.
- `colour`: the nodes' colour.

How it looks: one SVG with a band of 24 viewBox units for pointers, then a row of nodes 60 units apart, each a
sketched box split into a value cell and a narrow pointer cell with a dot, a sketched arrow with a small head from
the dot to the next node's left edge, the last node's pointer cell holding a slash, the index from 0 under each node.
Long values shrink their font. The drawing scales to the box.

Reacts to: everything `Fx` gives, `pick` (nodes from 1 at the head, filled in the colour with the value in the paper
colour), `set` (names are indexes from 0; a changed node flashes), `pointer` (indexes from 0, with -1 and the count
half a node outside, faint). Double-click editing rewrites the values with commas between them.

```json
{ "type": "chain", "id": "list", "at": { "x": 560, "y": 420 }, "items": ["3", "7", "12", "20"], "label": "head", "colour": "green" }
```

Differences from the request: none in behaviour. The label is HTML above the SVG, so the 110 unit default height
holds the label, the band and the nodes.

## print (step action, applies Output)

JSON name `print`. Effect `Output(IReadOnlyList<string> Lines)` in `Specs/Effects/Output.cs`.

Fields:

- `component` (required): the id of a window, meant for kind terminal; other kinds append too.
- `lines` (required): list of strings, everything printed so far. At most 12, each at most 80 characters.

How it looks: the window shows its body, then the lines under it in the same font without a prompt. Lines that match
what the window showed in the step before (compared from the top) appear at once; the rest are typed out with the
`Typing` helper, one after another over about 1.6 seconds, with a blinking block cursor after the last line. A step
without a `print` shows the body alone and forgets the lines, so the next `print` types everything again.

Views that react: window.

```json
{ "do": "print", "component": "out", "lines": ["5"] }
```

Differences from the request: scrolling is done by counting. The view works out how many lines the window's height
holds (its height less the bar and padding, over the line height) and drops the earliest lines beyond that, body lines
first, only while a `print` is on. A long line that wraps counts as one, so a window full of wrapped lines can still
overflow at the bottom.

## tree (component)

JSON name `tree`. Outline: None. Default size 360 by 240.

Fields:

- `root` (required): `{ "value": string, "children": list of nodes? }`, nested. At most 15 nodes, 3 children per
  node, 4 levels; `value` 1 to 8 characters.
- `label` (optional): at most 40 characters.
- `numbered` (optional): when true each node shows its level order position from 1 beside it.
- `colour`: the nodes' colour.

How it looks: one SVG scaled to the box: nodes as sketched circles of radius 18 viewBox units with the value inside,
sketched edges from parent to child, leaves spaced evenly left to right, each parent centred over its children,
levels 64 units apart, a margin above the root for pointers. The layout is in `Specs/Components/Tree/TreeLayout.cs`,
which also gives the level order every rule and effect counts by.

Reacts to: everything `Fx` gives, `pick` (level order positions from 1, in the order given: each picked node fills in
the colour with the value in the paper colour and wears a small accent badge above right with its place in the pick
list; the last picked node's ring pulses), `set` (names are positions from 1; a changed node flashes), `pointer`
(indexes are positions from 1, drawn as the name with a short arrow above the node). No double-click editing.

```json
{ "type": "tree", "id": "bst", "at": { "x": 560, "y": 80 }, "size": { "width": 400, "height": 260 }, "colour": "violet", "label": "binary search tree",
  "root": { "value": "8", "children": [ { "value": "3", "children": [ { "value": "1" }, { "value": "6" } ] }, { "value": "10", "children": [ { "value": "14" } ] } ] } }
```

Differences from the request: a parent with one child sits straight above it, so a binary tree with only a right
child does not show which side the child is on (see the gaps).

## Shared drawing helper

`Specs/Components/Tree/Sketch.cs` draws SVG path data that looks hand drawn (a rectangle, a circle, a line, each
wandering a little from a seed) for the calls, chain and tree views.
