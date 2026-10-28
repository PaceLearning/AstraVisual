# Programming, round two: requests

Pieces for the recursion lesson in `Findings.md`, most important first. The names below are free: none is a folder
under `Specs/Components` or `Specs/Actions`. All three are step actions over parts of a component, so they follow
`pick`'s convention and count parts from 1 (level order for a tree, from the head for a chain, from the left or top for
an array, line numbers for code, from the bottom for a call stack, from the top for a vars table). Like every state
action, each carries the whole snapshot for its component; several of one kind on one component in one step merge in
order, a later one winning on a part they share.

Each view should keep the parts it cannot place out of the drawing without complaint, as `set` and `pointer` do,
since the checker cannot see into the component.

## 1. reveal (step action, applies the effect Revealed)

What it is for: a structure that grows while the step plays. In the lesson the call tree holds only the calls made so
far, so that the learner sees it grow in the order the program makes the calls; with every node drawn from step 1 the
tree is a spoiler, and the learner cannot tell made calls from future ones. The same need comes up in a linked list
insert (the new node is not there yet), a binary search tree being built by inserts, a git history gaining commits,
and a queue filling. `hide` cannot do it: it hides a whole component, not part of one.

Fields:

- `component` (required): the id of a tree, a chain or an array.
- `positions` (required): the parts that are there, counting from 1 as `pick` does. May be empty (nothing is there
  yet, only the label). At most 16 entries.
- `ghost` (optional, bool): when true, the parts not listed are drawn faint and dashed instead of left out, for "these
  are coming". Without one, false.

Effect: `public sealed record Revealed(IReadOnlyList<int> Positions, bool Ghost) : Effect;`. A view merges every
`Revealed` of the step as a union.

How it looks:

- Tree: the layout is worked out from the whole spec and never changes, so nodes do not jump as others appear. A node
  that is not listed is not drawn, and neither is the edge into it. A node that was not shown in the step before fades
  in over 300 ms while the edge from its parent draws itself from the parent outward (a stroke dash offset animation on
  the sketched path). With `ghost`, unlisted nodes and their edges are drawn at 25 percent opacity with a dashed ring.
- Chain: the slots stay where the spec puts them. An unlisted node is not drawn and the arrow from the shown node
  before it runs straight to the next shown node, across the gap; when the node is revealed, it fades in and the arrow
  is redrawn through it. This is the "before and after" of a linked list insert and delete with no line retargeting.
- Array: an unlisted cell is drawn as an empty slot with a dashed outline and no value, its index still under it, so
  a growing dynamic array or a filling queue keeps its shape.

Effects it applies: `Revealed`. Views that react: tree, chain, array.

Example JSON:

```json
{ "do": "reveal", "component": "calltree", "positions": [1, 2, 4, 8, 9] }
```

```json
{ "do": "reveal", "component": "list", "positions": [1, 2, 4], "ghost": true }
```

Descriptor text should say plainly: a step without a `reveal` shows every part, so a growing structure needs a
`reveal` on every step until it is whole.

## 2. tint (step action, applies the effect Tinted)

What it is for: parts coloured by what they are, not just "picked". Recursion has three states that must be told apart
at a glance: a call waiting on the stack, the call that is running, and a call that has returned; and later a fourth,
work that was done twice. `pick` has one look and, on a tree, its fill and order badge are already taken by the call
order. Sorting needs the same thing (compared in one colour, swapped in another, sorted in green), as does a graph walk
(seen, in the queue, done). In the lesson `tint` also marks the code lines where waiting frames are paused, next to
the picked running line.

Fields:

- `component` (required): the id of a tree, chain, array, code, vars or calls.
- `positions` (required): the parts, counting from 1 as `pick` does. At least 1, at most 16.
- `colour` (required): one of the ten palette names.
- `look` (optional): `fill` (the part filled in the colour's fill, its text in the colour), `ring` (only the part's
  outline or a band at its left edge drawn in the colour, thicker), or `faint` (the part drawn at 35 percent opacity in
  the colour, for wasted or discarded). Without one, `fill`.

Effect: `public sealed record Tinted(IReadOnlyList<int> Positions, Palette Colour, TintLook Look) : Effect;` with
`TintLook` read as a lowercase name. A view gathers every `Tinted` of the step; on a part tinted twice, the later wins.

How it looks: on a tree, a chain or an array, the node or cell takes the look, and a tint replaces `pick`'s fill on
that part while `pick`'s order badge and the last picked node's pulse stay; on code, a tinted line gets a band at its
left edge (`ring`) or a background (`fill`) in the colour, under `pick`'s tint so the running line still reads first; on
vars and calls, the row or frame takes the look. Changing a part's tint from the step before cross fades over 300 ms,
so a node turning from orange to green reads as "this call just returned".

Effects it applies: `Tinted`. Views that react: tree, chain, array, code, vars, calls.

Example JSON:

```json
{ "do": "tint", "component": "calltree", "positions": [8, 9], "colour": "green", "look": "fill" }
```

```json
{ "do": "tint", "component": "fib", "positions": [4, 5], "colour": "orange", "look": "ring" }
```

## 3. badge (step action, applies the effect Badged)

What it is for: a few characters written on a part, without replacing the part's own text. In the lesson each call
in the tree wears the value it returned ("1", "0", "2", "3"), so the learner reads the answer being assembled upward
while each node still says which call it was. `set` would have to overwrite "f(2)" with "1" and lose the call; a popup
can only point at the whole tree. The same need: a cell's comparison count, "seen" on a graph node, the hash of a key,
a distance in Dijkstra, a memo hit.

Fields:

- `component` (required): the id of a tree, chain, array or calls.
- `badges` (required): list of `{ "part": int, "text": string }`. `part` counts as `pick` does, from 1; `text` 1 to 6
  characters. At least 1, at most 16, parts unique.
- `colour` (optional): one of the palette names for every badge of the action; without one, the accent. Two `badge`
  actions in different colours on one component both show.

Effect: `public sealed record Badged(IReadOnlyList<PartBadge> Badges, Palette? Colour) : Effect;`. The descriptor spells
out each item's shape in the field text, since the guide prints the record's C# name.

How it looks: a small rounded tag in the colour's fill with the text in the colour, mono font: on a tree, below right
of the node (the pick badge is above right, so the two never meet); on a chain or an array, under the value inside the
cell, above the index; on calls, at the frame's left edge (the `returns` tag is on the right). A badge that was not
there in the step before pops in (scale from 0.6 over 200 ms); one whose text changed flashes as `set` does.

Effects it applies: `Badged`. Views that react: tree, chain, array, calls.

Example JSON:

```json
{ "do": "badge", "component": "calltree", "colour": "green", "badges": [ { "part": 8, "text": "1" }, { "part": 9, "text": "0" }, { "part": 4, "text": "1" } ] }
```

## Changes to existing pieces

### calls: a frame's `line`

Change: `CallFrame` gains `line` (optional int, 1 to 999), the line the frame is on: for a waiting frame, the line where
it called the frame above it and will carry on. The view shows it as a small muted `@4` (or `line 4` when the frame is
wide enough) at the right of the frame's name line. Accepted in the component's `frames` and the `frames` action, and
written by double-click editing as `name @4: a = 1`.

Why: in recursion every frame runs the same code, so "where is each frame" is the question a learner cannot answer from
a single line pointer. Steps 3 and 5 of the lesson turn on fib(2) being paused at line 4 in one step and at line 5 in
the next; without `line` the only way to say it is a caption.

### calls: a frame's `key`

Change: `CallFrame` gains `key` (optional string, 1 to 12 characters, unique within a stack). When the frames of both
the last shown stack and the new one have keys, the view matches frames by key instead of by name and place: a frame
whose key is new slides in, one whose key is gone slides out, even when a frame of the same name takes its place.
Frames without keys keep today's behaviour. Changing only a keyed frame's vars or line flashes the changed value as
`set` does in `vars`.

Why: `Built.md` names this gap, and the lesson hits it in steps 5 and 8. fib(1) returns and fib(0) is called at the same
height in one step; by name both are `fib`, so the stack shows no pop and no push, which is exactly the event the step
is about.

### calls: the returned value drops into the caller

Change: when a frame that wore a `returns` tag in the last shown step is gone in this one, its tag does not fade with
it: it slides down onto the frame below over 350 ms and fades there. No new field.

Why: "the value goes back to whoever called" is the second half of every function lesson, and limitation 6 (nothing
moves between components) does not apply inside one view. Steps 5, 6 and 7 show the value landing in `a` or `b`; with
the tag dropping, the learner sees where it went instead of seeing it vanish and reappear.

### tree: react to reveal, tint and badge, with a fixed layout

Change: the tree view implements `IReactsToEffect` for `Revealed`, `Tinted` and `Badged` as described above, keeps its
layout from the whole spec whatever is revealed, and draws a tint in place of the pick fill while keeping the pick's
order badge. The descriptor gains a sentence on each.

Why: listed separately because it touches the layout code in `TreeLayout.cs`: the layout must not be computed from the
shown nodes only, or the tree would reshuffle at every step of the lesson.

### code: react to tint

Change: the code view implements `IReactsToEffect<Tinted>` (a left band for `ring`, a background for `fill`, dimmed
text for `faint`), drawn under `pick`'s tint.

Why: one running line plus several paused lines is the recursion picture; two picks of one look cannot tell them apart.

### pick: the descriptor names every piece it reaches

Change: the `pick` descriptor still says "lines of a code box, items of a list, layers of a stack, cells of an array,
rows of a table or bars of a chart. Only those components." Round one added vars rows, calls frames, chain nodes and
tree nodes, and for a tree the order of positions matters (it is the visit order shown in badges). The text should list
all ten and say that order.

Why: the guide is the only thing the AI reads. As written it tells the AI that picking tree nodes in call order, which
this whole lesson relies on, is not allowed.
