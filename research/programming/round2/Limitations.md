# Programming, round two: limitations

What still stands after round one and the core's new layout tools, ranked for the recursion lesson in `Findings.md`.
Places for a change: the board (the `Board` component in `AstraVisual.Canvas`), the canvas (its TypeScript drawing), the
spec model (`src/AstraVisual/Specs`), the step model (`StepSpec`, `StepActionSpec` and how the board gathers a step's
effects), the checker and linter (`src/AstraVisual/Validation`), and the guide the AI reads.

Lines that cannot change per step (round one's limitation 4) drop out of this list: the tree and the call stack draw
their own edges, so this lesson has no line component at all.

## 1. State does not carry across steps

What: effects are gathered per step, so every step restates every frame, every revealed node, every tint, every badge,
the pointer, the count and the hides.

Example: step 5 of the lesson is 14 actions for one tick of the trace (written out in `Findings.md`), and the eleven
steps come to about 120 actions. Most of them say nothing new: the reveal list only ever grows, the badges only ever
gain entries, and `hide memo, why` is written ten times. The badge list in step 9 repeats eight badges from earlier
steps to add one.

Why it matters: more than in binary search, because recursion's state is cumulative. The AI writing the board will
forget a badge or a reveal on one step, and that is the step where the learner sees a returned value vanish and come
back, which reads as a bug in the program rather than in the board. The snapshot rule is still right for jumping to a
step; the author needs a way to say "until I change it".

Change (step model): an optional `"keep": true` on a step action, as round one proposed: when the board gathers step N
it starts from the kept actions of earlier steps, each replaced by a later action of the same `do` on the same
component, then adds step N's own. For this lesson, adding `"grow": true` for list shaped actions (`reveal`, `badge`,
`print`) would merge with the kept action instead of replacing it, so step 9 says only "badge 1: 3". The guide says
which actions suit `keep` and which suit `grow`.

## 2. No sequencing inside a step

What: all of a step's actions start together, so one step is one snapshot and one tick.

Example: fib(4) is 9 calls and 9 returns, 18 ticks before any teaching; the lesson shows 9 snapshots. Step 7 folds the
call to fib(1) at position 5 and fib(3)'s return into one: the learner never sees the stack go from three fib frames to
four and back, which is the very "up and down" the step is named for. Step 9 folds the whole right subtree's return.
Showing all 18 ticks would make the lesson 20 steps, which is too long for a person pressing next.

Why it matters: recursion is the topic where skipped ticks hurt most, since the learner's mental model is exactly the
sequence of pushes and pops. Two speeds are needed: "explain this tick" and "run these ticks while I watch".

Change (step model and board): `"after": milliseconds` on a step action, delaying its effect inside the step, so step 7
can show the push at 0 ms, the base case at 800 ms and both returns at 1600 ms. Better still for traces, a step can carry
`"ticks"`: a list of action lists played one after another at a set pace, each a full snapshot like a step, with the
board's next button finishing the ticks first. The checker treats each tick like a step.

## 3. No showing or hiding a component per step

What: every component exists from step 1. `hide` blanks a view but not a board drawn outline, and must be repeated on
every step it applies to.

Example: the memo table is an `array` only because an array has no outline; the natural piece is a `vars` table named
`memo` with rows `fib(0)` to `fib(4)`, but a hidden vars still shows its empty box for ten steps. The `why` callout and
the memo need `hide` on ten and nine steps. The lesson also wants the call tree to grow node by node, which `hide`
cannot do at all, hence the `reveal` request.

Why it matters: "it does not exist yet" is a basic teaching move, and here the workaround chose the piece (array over
vars) for a drawing reason, not a teaching one.

Change (spec model, board, canvas): optional `"from"` and `"until"` step numbers on every component, as round one
proposed: not rendered, no outline, lines on it not drawn, ignored by the camera, outside those steps. The checker
rejects an action on a component that is not there on that step.

## 4. Step views sit on fixed sides, and nothing checks where they land

What: a popup is right of its anchor's top, a caption below its left, and the author cannot choose. The linter does not
measure step views at all.

Example: the board reserves a lane right of the tree (x 996 to 1260) and a strip under the stack, and every word in
the lesson goes in one of those two places. Step 8's popup about the second fib(2) sits at the tree's top right corner,
far from node 3; a popup on `fib` would land on the tree; a caption under the tree would land on the note and the
counter.

Why it matters: a trace board is dense, so the author designs the layout around the words instead of the picture, and
gets no warning when a view lands on a component.

Change: an optional `"side"` on view actions honoured by `SpecPlace` and the board (spec model and board); and the
linter measuring each step's views the way `Board.razor` places them (the registered size, the side, the 16 unit gap,
the stacking), warning when a view overlaps a component shown in that step or leaves the canvas (linter).

## 5. Parts cannot be anchored or addressed by the core

What: views and the camera anchor to whole components. `pick`, and the requested `tint` and `badge`, are each piece's
own way of reaching a part.

Example: "fib(2) again" should point at node 3, not at the tree. "Paused here" should sit beside line 4 of the code.
Three new pieces are requested in this round only to say things about parts, each reimplemented in every view.

Why it matters: the teacher's finger lands on a node, a line or a frame. Each new part effect costs a change to every
view that has parts.

Change (spec model and board): a part anchor such as `"at": "calltree#3"`, with a small `IHasParts` interface on views
that tells the board a part's rectangle, so `popup`, `caption`, `point` and the camera can use it; and a shared part
effect contract in the core so `pick`, `tint` and `badge` are one mechanism with different looks.

## 6. The checker cannot see inside a component

What: a position past the last part, a badge on a part that is not revealed, a pointer at a hidden node, or a frame
key used twice all pass and draw nothing or the wrong thing.

Example: the tree has 9 nodes, so `tint calltree [10]` passes silently; `badge` on part 6 in step 7, before node 6 is
revealed, would put a value under an empty space; a typo in step 8's pick list leaves a call order badge wrong with no
warning.

Why it matters: the more part addressed actions a lesson uses, the more of its JSON is unchecked, and this lesson is
almost all part addressed.

Change (checker): let a step action's validator receive the spec of the component it targets (for example an
`IChecksTarget<TComponentSpec>` the registration calls with the component), and let a component registration expose a
part count (`CountParts(spec)`), so every part action can reject positions that do not exist.

## 7. The learner cannot answer

What: a step can ask, but not take an answer.

Example: step 1 asks "how many calls do you think it takes?" and step 10 answers it, with nothing in between to hold
the guess. "What will fib(2) return?" before step 6 is the best question in the lesson and can only be rhetorical.

Why it matters: prediction before reveal is what turns the trace into learning.

Change (step model and board): a `choice` step action with options and an answer, and a `"reveal": true` flag on view
actions so a popup's text stays folded until clicked, as round one proposed.

## 8. Nothing moves between components

What: a value cannot travel from one component to another.

Example: a returned value going from the frame on the stack to its node's badge in the tree, tying the two pictures
together; the memo cell filling from the frame that computed it in step 11.

Why it matters: less here than in a swap, since the requested `calls` change moves the value inside the stack, which
is the half that matters most. The link between stack and tree is carried by colour instead.

Change (core): a step action view with two anchors (`from`, `to`, `text`) that draws a chip travelling between them,
which needs `SpecPlace` to accept two anchors and, with limitation 5, part anchors at both ends.

## 9. Piece limits that cap the lesson

What: sample limits rather than core ones, listed because they stop the obvious next board.

Example: fib(5) has 15 calls (the tree's maximum) but 5 levels (one more than it allows), so the lesson cannot put
fib(4) and fib(5) side by side to show the doubling. A tree node holds 8 characters, which fits `f(4)` but not
`fib(4)=3`.

Change (sample): raise the tree to 5 levels and 31 nodes, scaling node radius down when the layout is wide; the badge
request removes the need for longer node text.

## 10. The camera cannot frame a part

Example: step 8 would zoom on the two fib(2) subtrees side by side; the camera can only frame the whole tree.

Why it matters: mild, as in round one. This lesson's parts are big enough at the whole tree's zoom.

Change (spec model and board): a rectangle or a part anchor in `camera`, once limitation 5 exists.

## What find_space and lint_board help with, and what they miss

What they help with:

- Laying out the components. Every box in `Findings.md` keeps the 40 unit gap `find_space` uses, and the linter would
  have caught the first draft's 700 unit title running into the tree.
- Steps without a title or a camera: every step in the lesson has both, and the linter would name any that slipped.
- Lines through boxes and line labels on boxes: not needed here (no line components), but it would catch a reference
  arrow drawn across the stack in a later lesson.

What they miss for teaching boards:

- Step views. The linter measures components only, so a popup on `fib` landing on the tree, a caption under the tree
  landing on the note, a third popup on the tree landing on the terminal, or a popup on `out` leaving the canvas all
  pass. On a trace board these are the common collisions. Suggested: lint each step's views as placed by the board
  (limitation 4).
- Reserved space. Asked for a 240 by 100 box near `calltree`, `find_space` returns a corner in the lane right of the
  tree, which is exactly where every popup goes. Suggested: `find_space` and the linter count each step's views as taken
  space (with the board measured per step), or a board can mark areas as kept for words.
- Hiding that does not hide. A `hide` on a vars, a code box or a card leaves its outline, which is why the memo had to
  be an array; the linter knows each component's outline from its registration and could warn on `hide` aimed at an
  outlined piece.
- Snapshot drift. A step that forgets `hide memo` shows the memo for one step; a step that forgets a badge or a reveal
  entry makes a returned value blink out. Suggested: warn when an action of the same `do` on the same component is on
  steps k minus 1 and k plus 1 but missing on step k, and when a list shaped action (`reveal`, `badge`, `print`) loses
  an entry and regains it a step later. This is cheap and catches the AI's most likely mistake in this lesson.
- Consistency between pieces. Whether the stack in step 5 matches the tree's path (main plus positions 1, 2, 4, 9),
  whether the counter equals the number of revealed calls, whether the picked code line is the one the top frame is on:
  a linter cannot judge that, since it is the program's meaning. Suggested (guide): tell the AI to write the trace as a
  table first (tick, line, stack, values), as `Findings.md` does, and generate the steps from it; a later MCP tool could
  take that table and produce the steps.
- Whether a trace skipped a tick, or whether a camera framing three components and a popup (here x 40 to 1236) still
  reads at that zoom. The first is a teaching judgement; the second could be a warning when a step's framed area,
  views included, is most of the canvas, so the camera move does nothing.

## Gaps found while building

- Not seen in a browser. The user's app was running and held the sample's bin folder, so the new views were checked by
  compiling and by reading and checking the lesson's step 5 (plus a step using ghosts, tints and badges on a chain, an
  array, a vars table and a call stack) with the app's `BoardChecker`, not by looking at them. The animations (fade,
  edge draw, drop, pop, cross fade) and the badge sizes need a look in light and dark before the lesson page is built.
- The returned value lands on the caller, not in its variable. The dropping tag ends at the caller's middle on its
  right edge, and the caller's `a` flashes because its value changed, so the eye can follow it; but the view cannot know
  which local received the value. Suggested (calls): an optional `into` on a frame naming the local the returned value
  went to, so the tag can end on that local.
- Badges per part, not per action. Two `badge` actions on the same part show only the later one. Two colours on one
  part (a returned value and a memo hit) would need two slots per part.
- Ghost arrows on a chain arc above the ghost node into the pointer band, so a pointer over the gap can sit on the arc.
- Chain and array indexes count slots, not list positions. With nodes 1, 2 and 4 of a chain revealed, the indexes read
  0, 1 and 3, and `set` and `pointer` count the same way. Fine for a linked list insert seen as "the slot that fills",
  wrong for one taught as "the new node is now index 2".
- A pick, tint or badge on a part that is not revealed draws nothing, and the checker cannot tell. In this lesson that
  is what the author wants (pick and reveal list the same calls), but a typo in one list silently drops a badge.
- The line tag chooses `@4` or `line 4` from the component's width (300 board units), not the frame's measured width,
  because the view does not measure itself.
- The tree's badge and its `numbered` position share the node's lower right; on a badged node the number moves to the
  left. With a long badge and a long value the badge can reach the next node at the bottom level of a wide tree, since
  leaves are 56 units apart and a 6 character badge is about 35.
- Chain badges are drawn inside a 30 unit value cell in 7 unit text; a chain of 8 nodes in a 480 wide box draws them at
  about 7 pixels.
