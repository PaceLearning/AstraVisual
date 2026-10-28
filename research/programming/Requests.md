# Pieces to build for programming boards

Most important first. Every piece follows the sample's conventions: a spec record, a validator, a descriptor, a view
inheriting `EffectsView<TSpec>` wrapped in `Fx` where it is a component, and an effect record where it is an action.

One design rule runs through all of them: an action carries a whole snapshot of the state it sets, never a delta.
Effects are per step, so a step that does not restate a value shows the spec's value, and a learner who jumps to
step 7 sees exactly step 7. A view remembers what it last showed (a private field survives across steps, since the
board only changes parameters) and animates from that to the new snapshot; a view whose last shown state is null
shows the new snapshot without animation.

Position conventions: `pick` keeps counting parts from 1 as it does everywhere. `set` keys and `pointer` indexes on
an array, a chain and a tree use the number the piece shows beside its parts, so a learner reads the same number in
the code, under the cell and in the JSON. Arrays and chains show indexes from 0; a tree shows positions from 1 only
when asked to, and counts from 1 in level order.

## 1. vars (component)

What it is for: the variables of a running program, as a table of name, value and type, which a step rewrites with
`set`. It is the right side of every trace from stage 2 onward, the watch window of a debugger, the locals of the
caller beside a call stack, and the seen set and queue of a graph walk.

Fields:

- `items`: list of `{ "name": string, "value": string, "type": string? }`. At most 10 items. `name` at most 16
  characters, `value` at most 24, `type` at most 12. A `value` of `""` means not yet assigned.
- `label`: string, optional, at most 40 characters, such as "locals" or "watch".
- `colour`: the shared palette colour; values and the flash use it.

Default size 260 by 160; about 28 units per row plus 36 for the label and header. Outline: Rectangle (the board draws
the box).

How it looks: a header row with "name", "value" and, only when any item has a type, "type", in the muted colour and
the sans font. Rows under it: the name in the hand font, the value in the mono font in the component's colour, the
type in the muted colour. An unassigned value shows a faint short dash. When a `set` changes a value, that cell's
background flashes in the accent soft colour and fades over about 600 ms, and the value text swaps at once; a cell
whose value did not change stays still. Works in light and dark through the CSS variables. Emphasized: the header
turns accent.

Effects it reacts to: everything `Fx` gives (highlight, pulse, shake, bounce, appear, blink, strike, mark, glow),
`pick` (rows, counting from 1 at the top, tinted like a picked code line) and `set` (below). Double-click editing
rewrites the items as "name = value" lines.

Example JSON:

```json
{ "type": "vars", "id": "state", "at": { "x": 560, "y": 300 }, "size": { "width": 300, "height": 170 },
  "label": "locals", "colour": "orange",
  "items": [ { "name": "lo", "value": "" }, { "name": "hi", "value": "" }, { "name": "mid", "value": "" }, { "name": "target", "value": "23", "type": "int" } ] }
```

Stages: 2, 3, 4, 5, 6, 8, 9, 10, 11, 12. The mockup lesson uses it.

## 2. set (step action, applies the effect SetValues)

What it is for: showing a variable, a cell or a node taking a new value while the step plays. It is how assignment,
swapping, shifting and overwriting are shown. One `set` per component per step carries every value the step wants
shown; keys it leaves out keep the spec's value.

Fields:

- `component`: string, the id of a vars, array, chain or tree.
- `values`: object of string to string. At most 16 keys. Each value at most 24 characters. For a `vars` the keys are
  variable names; for an `array` or a `chain` the keys are the indexes shown under the cells, counting from 0, such
  as `"4"`; for a `tree` the keys are node positions in level order counting from 1. A key the component does not
  have is ignored by the view (the checker cannot see into the component, so the descriptor says this plainly).

Effect: `public sealed record SetValues(IReadOnlyDictionary<string, string> Values) : Effect;`. A view reads all
active `SetValues` with `Effects.OfType<SetValues>()` and merges them in order, so two `set` actions on one
component in one step both apply.

How it looks: the view shows the merged values in place of the spec's; cells whose value differs from what the view
last showed flash (accent soft background fading over 600 ms). In an array the cell text swaps and flashes; the
index under it never changes. A value of `""` shows the piece's empty look (a dash in vars, an empty cell in an
array).

Views that react: `vars`, `array` (add `IReactsToEffect<SetValues>` to the existing view), `chain`, `tree`.

Example JSON:

```json
{ "do": "set", "component": "state", "values": { "lo": "5", "hi": "9", "mid": "4", "target": "23" } }
```

```json
{ "do": "set", "component": "a", "values": { "2": "8", "3": "5" } }
```

Stages: 2, 3, 4, 7, 8, 9, 11, 12. The mockup lesson uses it on `state`.

## 3. pointer (step action, applies the effect PointAt)

What it is for: named fingers over a container: i and j over an array, lo, mid and hi in binary search, head and
tail of a queue, cur walking a linked list, a branch name on a commit. Moving a pointer between steps is the single
most used picture in algorithm teaching.

Fields:

- `component`: string, the id of an array, chain or tree.
- `pointers`: list of `{ "name": string, "index": int, "colour": palette? }`. At most 4. `name` at most 8
  characters. `index` counts like the piece shows: from 0 for an array or a chain, where -1 (before the first) and
  the item count (past the last) are allowed so a pointer can run off the end; from 1 in level order for a tree.
  `colour` is one of the ten palette names; without one, the accent.

Effect: `public sealed record PointAt(IReadOnlyList<PointerAt> Pointers) : Effect;` with
`public sealed record PointerAt(string Name, int Index, Palette? Colour);`. The view merges every active `PointAt`.

How it looks: in an array of direction row, a band of 24 units between the label and the cells holds the pointers.
Each pointer is its name in the hand font in its colour with a short SVG arrow under it pointing down at the middle
of its cell. Two pointers on the same index stack upward (the second sits above the first). A pointer at -1 or at
the count sits half a cell outside the row at 60 percent opacity. In a column array the band sits to the left of
the cells and the arrows point right. When a pointer was shown last step at another index, its `left` (or `top`)
transitions over 400 ms with an ease out; a pointer that was not shown fades in; one that is no longer listed fades
out. The array's default size grows to 320 by 110 to leave room for the band, and the descriptor says so.

On a chain the band sits above the nodes in the same way. On a tree a pointer is drawn as its name with a short
arrow above the node.

Views that react: `array` (extend the existing view), `chain`, `tree`.

Example JSON:

```json
{ "do": "pointer", "component": "a", "pointers": [ { "name": "lo", "index": 5 }, { "name": "mid", "index": 7, "colour": "violet" }, { "name": "hi", "index": 9 } ] }
```

Stages: 7, 8, 9, 12. The mockup lesson uses it on `a`.

## 4. calls (component) with its step action frames (applies the effect Frames)

What it is for: the call stack. Functions, recursion and the debugger picture all need frames that appear when a
function is called, hold its locals while it runs, and leave when it returns. The existing `stack` has fixed layers
and cannot grow, so a new piece is needed. The action sets the whole list of frames each step; the view works out
what was pushed and popped.

Component fields:

- `frames`: list of frames, bottom first (the first call, such as main, is first). At most 8. A frame is
  `{ "name": string, "vars": object of string to string?, "returns": string? }`. `name` at most 24 characters,
  `vars` at most 4 entries with values at most 16 characters, `returns` at most 16 characters. The spec's list is
  what shows when no step sets frames; usually one frame, or none.
- `label`: string, optional, at most 40 characters, such as "call stack".
- `colour`: palette colour of the top frame.

Default size 260 by 240; about 52 units per frame with vars, 36 without. Outline: None (the view draws its frames).

Action fields: `component` (the calls id) and `frames` (the same shape as the spec's list, the whole stack as it is
during the step).

Effect: `public sealed record Frames(IReadOnlyList<CallFrame> Stack) : Effect;` with
`public sealed record CallFrame(string Name, IReadOnlyDictionary<string, string>? Vars, string? Returns);` shared by
the spec and the effect.

How it looks: a pile that grows upward from the bottom of the box, each frame a rounded box drawn with an SVG hand
drawn rectangle (two slightly wobbly paths like the board's own outline) holding the name in the hand font on the
first line and the vars on the second as "n = 4, acc = 1" in the mono font. The top frame fills in the colour's fill
and has its name in the colour; lower frames are in the muted ink at 80 percent. A frame with `returns` shows a small
tag on its right edge reading "returns 6" in green. When the new snapshot has more frames than last shown, the new
ones slide down into place from above over 350 ms; when it has fewer, the leaving frames slide up and fade over 350
ms (the view keeps them in the markup until the animation ends). An empty stack shows the label and a faint "empty".

Effects it reacts to: everything `Fx` gives, `pick` (frames counting from 1 at the bottom, tinted) and `frames`.
Double-click editing rewrites the frames one per line as "name: a = 1, b = 2".

Example JSON:

```json
{ "type": "calls", "id": "stack", "at": { "x": 980, "y": 80 }, "size": { "width": 260, "height": 300 }, "label": "call stack", "colour": "teal",
  "frames": [ { "name": "main" } ] }
```

```json
{ "do": "frames", "component": "stack", "frames": [ { "name": "main" }, { "name": "factorial", "vars": { "n": "4" } }, { "name": "factorial", "vars": { "n": "3" } }, { "name": "factorial", "vars": { "n": "2" }, "returns": "2" } ] }
```

Stages: 5, 6, 12.

## 5. chain (component)

What it is for: a linked list, and anything that is nodes joined by next pointers (a git history, a queue of
callbacks). The learner must see that nodes are separate boxes, that each holds a value and a pointer to the next,
and that the last points at nothing. An `array` cannot show this; cards and arrows can but take ten components and
cannot be walked with a `pointer`.

Fields:

- `items`: list of strings, the node values in order from the head. At most 8, each at most 12 characters.
- `label`: string, optional, at most 40 characters, such as "head".
- `end`: enum `null` or `none`; without one, `null`, which draws a null mark after the last node. `none` draws
  nothing (an open chain, such as a history that continues).
- `colour`: palette colour of the nodes.

Default size 480 by 110; about 60 units per node including its arrow. Outline: None (the view draws nodes and arrows
in SVG so they can be tinted per node).

How it looks: a row of nodes, each a box split in two: a wider cell with the value in the hand font and a narrow
cell with a dot (the next pointer); from the dot a hand drawn SVG arrow with a small head reaches the next node's
left edge. The last node's narrow cell holds a slash and, with `end` null, a small "null" tag after it in the muted
colour. Under each node its index from 0 in the small muted font, as in the array. A band of 24 units above the
nodes holds pointers as in the array. A picked node fills in the colour with the value in the paper colour; a node
whose value changes by `set` flashes.

Effects it reacts to: everything `Fx` gives, `pick` (nodes counting from 1 from the head), `set` (keys are indexes
from 0), `pointer`. Double-click editing rewrites the values with commas between them.

Example JSON:

```json
{ "type": "chain", "id": "list", "at": { "x": 560, "y": 420 }, "items": ["3", "7", "12", "20"], "label": "head", "colour": "green" }
```

Stages: 7, 12.

## 6. print (step action, applies the effect Output)

What it is for: output appearing in a terminal as the program runs. Every first program is "print something", and
every algorithm trace ends with a result in the terminal. The window's body is what was on the screen before the
program ran; `print` carries every line printed so far, so each step is a snapshot and the learner can jump.

Fields:

- `component`: string, the id of a `window`, meant for kind terminal (other kinds append too, under their body).
- `lines`: list of strings, everything the program has printed so far, in order. At most 12 lines, each at most 80
  characters.

Effect: `public sealed record Output(IReadOnlyList<string> Lines) : Effect;`.

How it looks: the window shows its body, then the lines under it in the same mono font, without a prompt before
them (output has no prompt). Lines the view already showed in the previous step appear at once; the lines beyond
that are typed out with the `Typing` helper at the window's usual speed, one line after another, with a blinking
block cursor after the last. If the lines overflow the box, the earliest ones scroll out of view at the top, like a
real terminal.

Views that react: `window` (extend the existing view, which already reacts to `Typewrite`).

Example JSON:

```json
{ "do": "print", "component": "out", "lines": ["5"] }
```

Stages: 1, 9. The mockup lesson uses it in its last step.

## 7. tree (component)

What it is for: trees: a binary search tree, a tree of recursive calls, a file system, a DOM. The learner must see
parents over children and watch a traversal visit nodes in an order, with the order visible. Circles and lines can
draw a tree but need twenty components and cannot be visited in order.

Fields:

- `root`: a node `{ "value": string, "children": list of nodes? }`, nested. At most 15 nodes in all, at most 3
  children per node, at most 4 levels. `value` at most 8 characters.
- `label`: string, optional, at most 40 characters.
- `numbered`: bool, optional; when true each node shows its level order position (from 1) as a tiny number beside
  it, so the author and the learner can see what `pick`, `set` and `pointer` count.
- `colour`: palette colour of the nodes.

Default size 360 by 240; the view scales its layout to the box. Outline: None (the view draws everything in one
SVG with a viewBox, so the box size only scales it).

How it looks: nodes as hand drawn SVG circles of about 36 units with the value inside in the hand font, edges as
slightly wobbly lines from parent to child, laid out tidily: leaves spaced evenly left to right, each parent centred
over its children, levels evenly spaced top to bottom. Picked nodes fill in the colour with the value in the paper
colour, and each picked node shows a small badge above right with its order in the pick list (first picked shows 1,
second 2), so `pick` with positions `[1, 2, 4]` reads as a visit order. The last picked node also has a soft pulse of
its ring. A `set` value change flashes the node. A `pointer` is drawn as its name above the node with a short arrow.

Effects it reacts to: everything `Fx` gives, `pick` (level order from 1, ordered as given), `set` (keys are level
order positions from 1), `pointer` (index is a level order position from 1). Double-click editing is not needed for
this piece in this round.

Example JSON:

```json
{ "type": "tree", "id": "bst", "at": { "x": 560, "y": 80 }, "size": { "width": 400, "height": 260 }, "colour": "violet", "label": "binary search tree",
  "root": { "value": "8", "children": [ { "value": "3", "children": [ { "value": "1" }, { "value": "6" } ] }, { "value": "10", "children": [ { "value": "14" } ] } ] } }
```

Stages: 6, 8, 9.

## 8. hide (step action, applies the effect Hidden)

What it is for: a thing that does not exist yet, or no longer does: the node about to be inserted into a linked
list, the second code box before the function is called, the stale arrow after a reference is rebound. Since effects
are per step, a component that should appear on step 5 is hidden in steps 1 to 4 by putting `hide` on each of them.
That is the inverse of what an author wants, and the real fix is in `Limitations.md`, but for short lessons it
works today.

Fields:

- `components`: list of ids, at least one.

Effect: `public sealed record Hidden : Effect;`, handled in `Fx` like Blink: while it is on, the wrapper's content has
`visibility: hidden` so nothing is drawn and nothing is clickable. Views that inherit `EffectsView` get it for free.

Where it works: cleanly on every piece registered with `Outline.None` (note, text, tag, callout, quote, key, person,
database, icon, image, sticker, window, stack, array, progress, and the new chain, calls and tree). On an outlined
piece (card, circle, diamond, frame, code, list, table, bars, counter, vars) the board still draws the hand drawn
outline, so the descriptor must say to use it only on pieces without an outline. Lines do not react to it.

Example JSON:

```json
{ "do": "hide", "components": ["newnode", "nulltag"] }
```

Stages: 7, 11.
