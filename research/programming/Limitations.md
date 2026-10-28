# What the library cannot do that programming teaching needs

Ranked by how much each one blocks good teaching. The first three block the shape of a trace lesson; the rest cost
clarity or polish. Each gives an example from the stages in `Findings.md`, why it matters, and a change with a
place: the board (the `Board` component in `AstraVisual.Canvas`), the canvas (its TypeScript drawing of outlines
and lines), the spec model (`src/AstraVisual/Specs`), or the step model (`StepSpec`, `StepActionSpec` and how the
board gathers a step's effects into `ComponentView.Effects`).

## 1. State does not carry across steps

What: effects are gathered per step and cleared when the step changes, so a step that does not restate a pointer,
a variable or a frame shows the spec's value. Every trace step must restate everything.

Example: the while loop of stage 4, three iterations of four lines, is twelve steps, each repeating the `set` of
four variables and the `pointer` of two names even when one line changed one value. The call stack of stage 6 at
depth four is restated as a list of four frames on every step of the unwinding.

Why it matters: the JSON for a trace lesson is three to five times longer than the trace itself, which the AI
writing it gets wrong exactly where a learner is watching closest: it forgets to restate `hi` on step 9 and the
pointer vanishes for one step. The snapshot rule in `Findings.md` is the right default for jumping to a step, but
the author should be able to say "keep this until I change it".

Change: in the step model, an optional `"keep": true` on any step action. When the board gathers the effects of
step N, it starts from the kept actions of steps 1 to N minus 1, each replaced by a later action of the same `do`
on the same component (or by one with `"keep": false`), then adds step N's own actions. The checker already walks
every step; it only needs to validate kept actions once. Where: `StepActionSpec` gains the flag; the effect
gathering in the board (where `ComponentView.Effects` and `Step` are set) folds kept actions forward; the guide says
that `keep` suits state actions (`set`, `pointer`, `frames`, `print`, `hide`) and not one shot ones (`shake`,
`appear`).

## 2. No sequencing inside a step and no auto play

What: all of a step's actions start together, there is no "after 800 ms", and the person presses next for every
step. A view can animate on its own, but the author cannot say "pick the condition, then half a second later move
the pointer".

Example: stage 1 wants the line to light and then the output line to appear, which is one thought. Stage 4 wants a
loop to run six ticks while the teacher says "watch". Today both are two or six separate steps, and the learner's
thumb on next becomes the clock.

Why it matters: tracing has two speeds, "explain this tick" and "run these ticks"; a board that only has the first
makes every lesson long, and the AI then skips ticks to keep the step count down, which is where learners get lost.

Change: in the step model, `"after": milliseconds` on a step action (the board delays that effect's start inside the
step, so the view's `OnEffect` runs late; the step's view actions appear late as well) and `"hold": milliseconds` on
a step (the board advances to the next step after the hold unless the person pauses). Where: `StepActionSpec` and
`StepSpec` in the spec model; the board's step player; the checker limits both to a few seconds.

## 3. No showing or hiding a component per step

What: every component is on the board from step 1. The requested `hide` effect blanks a view, but the canvas still
draws an outlined piece's outline and every line anchored on it, and it must be repeated on every earlier step.

Example: the linked list insertion of stage 7 (the new node and its arrow are not there until step 4), the callee
code box of stage 5 (it should appear when the call happens), the new reference arrow of stage 11 after a rebinding.

Why it matters: "the thing comes into existence" is half of data structure teaching, and lines are the half that
`hide` cannot reach.

Change: in the spec model, optional `"from": stepNumber` and `"until": stepNumber` on every component (counting
steps from 1). The board does not render the view, the canvas does not draw the outline or the stroke, lines anchored
on a hidden component are not drawn, and the camera ignores hidden components when it frames a step. Where:
`ComponentSpec` (two optional ints), the board's per step rendering, the canvas outline and line drawing, the camera
in the board. The checker rejects a step action that targets a component hidden on that step.

## 4. Lines cannot change per step

What: a line's `from`, `to` and `via` are fixed, it is solid, it has one label in the middle, and it cannot flow.
Only `highlight` (Emphasize) changes how a line is drawn.

Example: relinking a node's next pointer in stage 7, rebinding a reference to another object in stage 11, a request
travelling from the browser to the server and the response coming back in stage 12, a merge commit joining two
branches.

Why it matters: in the heap picture, references are arrows and the lesson is that arrows move. Today a rebinding
needs two arrows, one struck out, which teaches "there are two arrows".

Change: effects on lines, honoured by the canvas: `Retarget(to anchor)` with the line tweening to its new end,
`Dashed` (a null or a weak reference), and `Flow(direction)` (a dash offset animation along the path, one line of
canvas or CSS). Where: the canvas line drawing, the spec model so that step actions can target lines with effects
the way they target components (the checker already knows which ids are lines), and the sample's step actions
`connect`, `dash` and `flow`.

## 5. Effects and step views address whole components, not parts

What: `pick` is the only per part effect and has one look (a tint). `glow`, `mark`, `highlight` and the step views
`popup`, `caption`, `point` and `number` anchor to a whole component.

Example: comparing in a sort, stage 9: cell i in one colour, cell j in another, and when they swap both in red.
"Point at line 4" of a code box. A `number` badge on a tree node.

Why it matters: the teacher's finger lands on a cell or a line, not on the array. Two picks of one look cannot say
"this one versus that one". The requested `pointer` with colours covers the array case, but code lines, table rows
and list items are left with a single tint.

Change: two parts. In the sample now: `pick` gains an optional `colour` and views read every active `Pick`, so two
picks with two colours can coexist. In the core later: a part anchor in the spec model, such as `"at": "search#4"`
(component id, part number), accepted by `SpecPlace` and the layout geometry, where the board asks the view for the
part's rectangle through a small `IHasParts` interface on the view. Where: `Specs/SpecPlace` and `Layout` in the
core; the sample's `Pick` effect.

## 6. Nothing moves between components

What: a component's place is fixed. A view may translate itself with CSS while an effect is on, but the outline
stays, lines do not follow, and the camera does not follow.

Example: the two cells of a swap crossing over in a sort (stage 9), the return value sliding from the popped frame
into the caller's variable (stage 5), a value leaving the queue's head (stage 7), a packet going browser to server
(stage 12).

Why it matters: motion is how a learner sees "copied there" rather than "changed here and also changed there". The
requested pieces fake it with flashes, which is good enough for values and not for a swap.

Change: a core `MoveTo(Point)` effect honoured by the board and the canvas (outline and anchored lines tween with
the view), and a step action with two anchors (`from`, `to`, `text`) that draws a small chip travelling between
them over the step. The second needs `SpecPlace` to accept two anchors. Where: the canvas for `MoveTo`, the
core's step action placement for a two anchor view.

## 7. Step views sit on fixed sides and stack

What: a popup is always right of its anchor, a caption always below, and several on one anchor stack after each
other. The author cannot pick the free side.

Example: the mockup board: a popup on the code box (left column) lands on the array (right column); a caption under
the array lands on the vars table beneath it.

Why it matters: trace boards are dense by nature (code, data, variables, output all in view), so the fixed side
collides often and the author moves components to make room for words rather than for the picture.

Change: an optional `"side": "left" | "right" | "above" | "below"` on view actions, honoured by `SpecPlace`, with
the registered side as the default; or the board choosing the side with the most free room. Where: `SpecPlace` and
the board's placement in the core.

## 8. The learner cannot answer

What: the only interaction is editing a component by double-click and drawing with the pen. A step cannot ask a
question and hold the answer until the learner commits.

Example: "what will mid be?" before step 3 of the mockup; "which branch runs?" in stage 4; "how many comparisons
for 1000 items?" in stage 10.

Why it matters: prediction before reveal is the strongest move in programming teaching, and a board that only
reveals makes the learner a spectator.

Change: a `choice` step action (`question`, `options`, `answer`) that the board shows as a view with buttons and
reveals the right one when pressed, and a `"reveal": true` flag on any view action so it stays folded until the
learner clicks it. Where: the step model and the board (the views exist in the sample; the folding and the pressing
need the board to keep a tiny bit of per step state).

## 9. The camera cannot frame a part or a rectangle

What: the camera fits whole components.

Example: zooming on cells 5 to 6 of a 16 cell array at the end of a binary search, or on lines 4 to 6 of a 30 line
program.

Why it matters: mild. Lessons can be written with short code boxes and short arrays, and the requested pieces keep
their parts large enough to read at the whole component's zoom.

Change: let `camera` accept a rectangle `{ "x", "y", "width", "height" }` as well as ids, or a part anchor once
limitation 5 is done. Where: `StepSpec.Camera` in the spec model and the camera in the board.

## 10. Text inside views is plain

What: popups, captions and notes show plain text; no inline code font, no bold, no formulas beyond what plain text
can say. Code boxes do not scroll, so a program longer than the box must be split.

Example: stage 10 writing "O(n log n)" and "n squared" in a popup; stage 3 wanting `"3" + "4"` in a mono font
inside a sentence; a 30 line program in stage 5.

Why it matters: least of the list. Plain text reads fine on a hand drawn board, and code can be cut into the
function the step is about.

Change: in the sample's view actions, a tiny inline markup (backticks for the mono font) rendered by the views; no
core change. For code, a `from` line field on `code` so a box shows a window of a longer listing, which is a sample
change too.

## Gaps found while building

Found while building the pieces in `Built.md`. None needed a core change to work around, but each is a place where
the lesson author has less than the request asked for.

- Maps in JSON. The guide the AI reads turns list types into words but prints a dictionary as its C# type name, so
  the `values` of a `set` and the `vars` of a frame are lists of `{ "name", "value" }` records instead of objects.
  Letting `BoardGuide.Words` say "an object of text to text" for a dictionary would allow the shorter object form.

- The checker cannot see into a component. A `set` name the component does not have, a `pointer` index past an
  array's count or a tree's last node, and a `pick` position past the last part all pass checking and draw nothing.
  Catching them needs the core to hand a component's spec to the effect's validation, which is limitation 5's part
  anchor problem from the other side.

- The pointer band is always there. The array keeps a 24 unit band (64 wide for a column) between its label and
  its cells even when no step points at it, so the cells do not jump when pointers come and go; every array on an
  existing board loses that much cell height. A band that only appears when the board has a `pointer` on that
  array would need the view to know the whole board's steps, which it does not.

- A tree with one child cannot show the side. The layout spaces leaves evenly and centres each parent over its
  children, so a binary search tree node with only a right child sits straight above it, which hides the thing a
  BST lesson is about. A `side` on a node (left or right) or a `binary` flag on the tree, leaving an empty slot for
  the missing child, is a sample change for the next round.

- Terminal scrolling counts lines. The window cannot measure its own text, so `print` drops the earliest lines
  once more lines than the window's height holds are on the screen, from the height in the spec and the font's
  line height. A long line that wraps counts as one, so a screen of wrapped lines can still overflow at the bottom.
  Keep printed lines short, or make the window taller.

- Pushed and popped frames are told apart by name. The call stack compares the new stack with the last one from the
  bottom and treats a frame whose name stays at the same place as the same frame, so replacing `f` by another `f` in
  one step, or changing only a frame's vars, does not animate. Giving frames an id would make that exact.

- Frames beyond the box clip at the top. A call stack does not shrink its frames to fit: with 8 frames of 52 units
  the box needs to be about 460 tall. The descriptor says the height per frame so the author can size it.

- Pointers just outside a chain draw outside its SVG. A pointer at -1 or at the count sits half a node outside the
  row, which is outside the chain's viewBox; the SVG lets it overflow, but if the board's box ever clips its view it
  would be cut. On the array the same pointers sit inside the band's overflow and show fine.

- Editing drops what a frame returns. Double-click editing of a call stack writes frames as `name: a = 1`, with no
  place for `returns`, so a frame keeps its `returns` only while its name stays at the same place.
