# Programming, round two: pieces as built

Every new piece is registered in `samples/AstraVisual.Sample/Specs/Subjects/ProgrammingSpecs.cs` with one
`[JsonSerializable]` each in `Specs/Subjects/ProgrammingJson.cs`. The three new effects are in `Specs/Effects/`
(`Revealed.cs`, `Tinted.cs`, `Badged.cs`) and registered with `AddEffect`. The `pick` descriptor change was already
done before this round and was not touched.

Three helpers give every view the same behaviour, one per action folder:

- `Specs/Actions/Reveal/RevealedParts.cs` merges every `Revealed` of the step as a union (every part when there is
  none, ghost when any reveal asks for it) and remembers what the view showed in the step before, so a part that
  just appeared can fade in. A redraw in the same step with the same parts keeps the arriving parts, so an animation
  is not cut short by a pointer fading out.
- `Specs/Actions/Tint/PartTint.cs` gathers every `Tinted` of the step by position, the later winning, and gives each
  part a class (`tint-fill`, `tint-ring`, `tint-faint`) and the CSS variables `--tint` and `--tint-fill`. Every view
  gives the tinted properties a 300 ms transition, which is the cross fade.
- `Specs/Actions/Badge/ShownBadges.cs` gathers every `Badged` of the step by part, the later winning, and marks a
  badge that was not there before (pops in) or whose text changed (flashes, its element keyed by a run so it is made
  again). As with `set`, nothing animates the first time a view shows.

The lesson's step 5, written out in `Findings.md`, together with a step using ghost reveals, tints and badges on a
chain, an array, a vars table and a call stack, was read and checked with the app's `BoardChecker`: it passes. A board
with a duplicate frame key, a line of 1000, a reveal position of 0, a 7 character badge, two badges on one part, an
empty tint and a reveal or badge on a vars table fails with one message for each.

## reveal (step action, applies Revealed)

JSON name `reveal`. Effect `Revealed(IReadOnlyList<int> Positions, bool Ghost)`. Files in `Specs/Actions/Reveal/`.

Fields:

- `component` (required): the id of a tree, a chain or an array.
- `positions` (required): the parts that are there, from 1 as `pick` counts (tree nodes in level order, chain nodes
  from the head, array cells from the left or top). May be empty; at most 16; each at least 1.
- `ghost` (optional bool): the parts not listed are drawn faint and dashed instead of left out. Without one, false.

Views that react: tree, chain, array. Several reveals on one component in one step add up. The descriptor says that a
step without a reveal shows every part, so a growing structure needs one on every step until it is whole.

How it looks:

- Tree: the layout is always the whole spec's (`TreeLayout.Of(Spec.Root)`, as in round one), so nodes never move. A
  node not listed is not drawn, nor the edge into it. A node not shown in the step before fades in over 300 ms while
  its edge draws from the parent outward (`pathLength="1"` and a stroke dash offset animation on the sketched path).
  With `ghost`, unlisted nodes and their edges are at 25 percent opacity with a dashed ring and a dashed edge.
- Chain: nodes keep their slots. A node not listed is not drawn, its index is not drawn, and the arrow from the shown
  node before it runs straight across the gap to the next shown node. The last shown node gets the slash and the null
  tag. A node just shown fades in and the arrows into and out of it draw themselves. With `ghost`, unlisted nodes are
  faint and dashed with their index, and an arrow that passes over one arcs above it instead of running through it.
- Array: a cell not listed is an empty slot with a dashed outline, no value, its index still under it. With `ghost`,
  the slot also shows its value faintly. A cell just shown fades in.

```json
{ "do": "reveal", "component": "calltree", "positions": [1, 2, 4, 8, 9] }
```

```json
{ "do": "reveal", "component": "list", "positions": [1, 2, 4], "ghost": true }
```

Differences from the request: on a chain with `ghost`, the arrow across a ghost arcs above it (the request only
describes the straight arrow, which would run through the faint box). A pick, tint, badge or pointer on a part that is
not drawn draws nothing; on a ghost, a pointer still shows but a pick, tint or badge does not.

## tint (step action, applies Tinted)

JSON name `tint`. Effect `Tinted(IReadOnlyList<int> Positions, Palette Colour, TintLook Look)`, with `TintLook`
(`fill`, `ring`, `faint`) in `Specs/Actions/Tint/TintLook.cs` read through `LowercaseEnumConverter`. Files in
`Specs/Actions/Tint/`.

Fields:

- `component` (required): the id of a tree, chain, array, code, vars or calls.
- `positions` (required): parts from 1 as `pick` counts; at least 1, at most 16, each at least 1.
- `colour` (required): one of the ten palette names.
- `look` (optional): `fill`, `ring` or `faint`. Without one, `fill`.

Views that react: tree, chain, array, code, vars, calls. Every tint of the step is gathered, the later winning on a
part. A change of tint from the step before cross fades over 300 ms.

How it looks:

- Tree and chain: `fill` fills the node in the colour's fill with the value and outline in the colour; `ring` keeps
  the plain fill and draws the outline in the colour, thicker; `faint` is the fill look at 35 percent opacity. A tint
  replaces the pick's fill; the pick's order badge and the last picked node's pulse stay.
- Array: the same three looks on the cell (fill and border, a 3 px border, faint), in place of the pick's fill.
- Code: `ring` a 4 px band at the line's left, `fill` the colour's fill as background with a thin band, `faint` the
  line's text in the colour at 35 percent. A picked line draws its accent tint over any of these, so the running line
  still reads first.
- Vars: the row; `fill` colours the cells' background and the name, `ring` a band at the left of the name cell,
  `faint` the row at 35 percent in the colour. A tint replaces the pick's accent on that row.
- Calls: the frame's sketched box; `fill` fills it and colours the name, `ring` strokes it in the colour, thicker,
  `faint` fades it. A tint replaces the top frame's colour and the pick's accent.

```json
{ "do": "tint", "component": "calltree", "positions": [8, 9], "colour": "green", "look": "fill" }
```

```json
{ "do": "tint", "component": "fib", "positions": [4, 5], "colour": "orange", "look": "ring" }
```

Differences from the request: none in behaviour.

## badge (step action, applies Badged)

JSON name `badge`. Effect `Badged(IReadOnlyList<PartBadge> Badges, Palette? Colour)`, with
`PartBadge { Part, Text }` in `Specs/Actions/Badge/PartBadge.cs` shared by the JSON and the effect. Files in
`Specs/Actions/Badge/`.

Fields:

- `component` (required): the id of a tree, chain, array or calls.
- `badges` (required): list of `{ "part": int, "text": string }`, the descriptor spelling the shape out. `part` from
  1 as `pick` counts; `text` 1 to 6 characters. At least 1, at most 16, parts unique.
- `colour` (optional): a palette name for every badge of the action; without one, the accent.

Views that react: tree, chain, array, calls. Every badge of the step is gathered, so two actions in different colours
on different parts both show; on a part badged twice the later wins.

How it looks: a small rounded tag in the colour's fill with the text in the colour, mono font, bold. Tree: below right
of the node (the pick's badge stays above right); when the tree is `numbered`, a badged node's position number moves to
its left so the two do not meet. Chain: inside the value cell under the value, which moves up and shrinks a little;
the index stays under the node. Array: under the value inside the cell, above the index. Calls: at the left of the
frame's name line, before the name (the `returns` tag stays on the right). A new badge pops in (scale from 0.6 over
200 ms); one whose text changed flashes in the accent over 600 ms.

```json
{ "do": "badge", "component": "calltree", "colour": "green", "badges": [ { "part": 8, "text": "1" }, { "part": 9, "text": "0" }, { "part": 4, "text": "1" } ] }
```

Differences from the request: on calls the badge sits in the name line before the name rather than on the frame's
left edge, because the pile clips anything past its sides and a tag over the edge would cover the name. Two badges on
the same part do not both show; the later wins.

## Changes to existing pieces

### calls and frames: `line`, `key`, the returned value dropping, tint and badge

- `CallFrame` gained `line` (optional int, 1 to 999) and `key` (optional string, 1 to 12 characters). The rules are in
  `CallFrameValidator`; `CallFrameValidator.KeysUnique` is used by both the component's and the `frames` action's
  validators so keys are unique within a stack. Both descriptors spell the new shape out and their examples use them.
- The line shows as a small muted mono tag after the name: `@4`, or `line 4` when the component is at least 300 board
  units wide (the lesson's stack is 400, so it reads `line 4`). Popped frames keep their line tag while they fade.
- Matching: the view walks both stacks from the bottom while the frames are the same call, which is the same key when
  both frames have one and the same name otherwise (so the lesson's unkeyed `main` matches by name and its keyed `fib`
  frames by key). Frames above the matched ones slide in; frames that are gone slide out. So fib(1) leaving and fib(0)
  arriving at the same height is now a pop and a push.
- A matched frame whose line or a local's value changed flashes that value (accent soft background, 600 ms), the
  local values now being separate spans. This applies to unkeyed frames matched by name too, which only improves on
  round one, where nothing moved.
- A popped frame now fades where it was (it is placed absolutely at its old height) instead of above the new top, so
  a push and a pop at the same height read as one frame replacing another.
- A popped frame that wore `returns` hands its tag to a separate element that starts at the frame's middle, slides
  down onto its caller's middle over 350 ms and fades there over the next 350 ms. The caller is the frame below it in
  the stack shown before: a kept frame (measured where it is now) or a frame popped with it. A popped bottom frame's tag
  fades in place.
- Double-click editing reads and writes `name @4: a = 1, b = 2`; a frame at the same place with the same name keeps its
  key and its `returns`.
- The view reacts to `tint` (frames from 1 at the bottom) and `badge` (same count), as above.
- A redraw of the same stack in the same step changes nothing, so a push, pop, drop or flash is not cut short.

### tree

Reacts to `reveal`, `tint` and `badge` as above. The layout was already worked out from the whole spec; the doc of
`TreeLayout` now says so, and the view never lays out from the shown nodes. The descriptor gained a sentence for each
of the three. The `last` class on the node group was dropped (the CSS never used it).

### chain

Reacts to `reveal`, `tint` and `badge` as above. Arrows are now drawn before the nodes, from each shown node to the
next shown one, keyed by the pair so a new arrow is a new element that draws itself. Pointers are not placed on nodes
that are not drawn. The descriptor gained the three.

### array

Reacts to `reveal`, `tint` and `badge` as above. A cell is now a column holding the value and the badge. The descriptor
gained the three.

### code

Reacts to `tint` (`Tinted`), drawn under `pick`'s tint. The descriptor says so.

### vars

Reacts to `tint` (rows from 1 at the top). The descriptor says so.
