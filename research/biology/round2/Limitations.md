# Biology round two: limitations

What still stands after round one and the core change, ranked by how much it hurts the natural selection lesson in
`Findings.md`. Each has a concrete example from that lesson, why it matters, and a suggested change with where it would
go. The core change added layout and lint tools, not step or drawing abilities, so every round one limitation about
steps, motion, lines and nesting still holds; they are re-ranked here, not repeated. A section at the end covers what
`find_space` and `lint_board` do and miss for teaching boards.

## 1. State does not carry from one step to the next

Example. The bark turns black in step 4 and must stay black until step 10, so steps 5 to 9 each restate
`tone moths 85`. Generation 6 is reached in step 7 and steps 8 and 9 restate `shift moths [4, 36]`. Step 11 restates
the last generation so the summary does not show generation 1. Of the eleven steps, seven carry an action whose only
job is to say "as before". Pressing Previous from step 7 to step 6 is right only because step 6 restates too.

Why it matters. Evolution is the most cumulative story in biology: each generation is built from the last. When a
restated `shift` replays, the population is seen to jump back and redo (unless the view change in `Requests.md` lands),
which is the opposite of the teaching point. Restating also multiplies the AI's chances to get a number wrong between
steps, and a wrong restated number passes every check.

Suggested change. Step model: an optional `keep` on a step action (true keeps its effect on later steps until another
action of the same kind on the same component replaces it, or a `clear` action ends it), resolved by the board's step
player as the union of kept effects up to the current step, so Previous also works. Views need no change; a view that
tweens should start from the effect it was showing when a replacing effect arrives. Where: `StepActionSpec` and the
step player in the core and `src/AstraVisual.Canvas`. Guide: one sentence on `keep` beside the camera rule.

## 2. A step cannot change a component's fields, so every change needs its own action

Example. The lesson needs the bark to darken (a new `tone` action), the mix to change (`shift`), some moths to die
(`cull`), and would like the population's label to read "generation 6" (not possible; a separate counter stands in).
Round one needed `unzip`, `balance`, `heat`, `catalyse`, `set` and `frames` for the same reason.

Why it matters. Every visible change of state is a request, a record, an effect, a validator, a descriptor and a view
change before a teacher can use it, so the library always lags what lessons need. Many of these are simply "this
field has another value now": the tone, the label, the counts, the punnett's `filled`.

Suggested change. A core `change` step action: `{ "do": "change", "component": "moths", "with": { "tone": 85,
"label": "generation 6" } }`. The core merges `with` into the component's spec for the step, re-reads it with the
component's JSON information, runs the component's own validator on the result (so a bad value is refused with the
usual fix message), and hands the view the patched spec; a view that wants to animate the change compares old and new
in `OnParametersSet`. With `keep` from limitation 1 this becomes a state model. Where: core step actions and the board's
spec delivery to views. Bespoke actions stay for changes that are not a field (`cull`, `move`).

## 3. No order inside a step

Example. One generation is two events: birds eat, then survivors breed. Today they are steps 5 and 6. Worse, step 7
jumps from generation 2 to 6 in one tween, so the four generations of eat and breed that make the S curve are never
seen; the trend's points 3 to 6 appear at once rather than one per generation.

Why it matters. The engine of selection is a loop repeated many times, and the repetition is the point: small edges
compound. A learner who sees one cycle and then a jump has to take the compounding on trust.

Suggested change. As in round one: an optional `after` (seconds) on every step action, scheduled by the step player.
Here it would let step 7 run `cull` at 0, `shift` at 2, `count` at 2, `pick share` at 2, then again at 4 and 6. A step
level `repeat` with a list of action groups would make "do this four times, with these values" shorter still. Where:
`StepActionSpec` and the step player.

## 4. The guide does not say which components a shared action works on

Example. The pick descriptor says "Only those components" and lists code, list, stack, array, table and bars. The
lesson picks Punnett cells and would pick trend points; the registry accepts both because the views react to `Pick`,
but an AI writing from the guide is told it cannot. The count descriptor's field says "The id of the counter to count"
while the lesson counts a counter and round one counted crowds and atoms. When the population gains `Cull` and `ToneTo`,
the `strike`, `cull`, `tone` and `shift` descriptions each need hand updates too.

Why it matters. Pieces the AI is not told about do not get used, which is how round one's `population` went unused.
Every new reacting component makes a shared descriptor more wrong.

Suggested change. Guide: generate, under each step action, "Works on: ..." from the registrations, listing every
component type whose view implements `IReactsToEffect<T>` for the effect the action applies, and under each component,
"Steps can: pick, count, shift, ...". The registry already knows both sides because it refuses an effect on a view that
does not react. Where: the guide generator in `src/AstraVisual`. Descriptors then describe the action, not its targets.

## 5. A component cannot enter or leave at a step

Example. The genotype population (`genes`) is the reveal of step 9, but it is on the board, faded, from step 1, so an
attentive learner sees "dark Cc" in its legend before the lesson has earned it. The bird is the same: it sits in the
lane from step 1. `appear` animates it in but it was already there; `hide` would have to be restated on steps 1 to 8.

Why it matters. Teachers build a board up; a reveal that was visible all along is not a reveal. On a chalkboard you
draw the thing when you need it.

Suggested change. Optional `from` and `until` on `ComponentSpec` (step numbers counting from 1): before `from` and after
`until` the component is not drawn, and the step where it starts plays its `appear` by default. The linter can then
check overlaps only between components present in the same step, which also allows two components to share a place at
different times. Where: `ComponentSpec`, the board's render loop, and `BoardLinter`.

## 6. Values inside an action are not checked against the component they target

Example. `shift moths [4, 36, 0]` on a two trait population, `cull moths [40, 1]` on 36 pale moths, `pick share [11]` on
a ten point trend, `tone` with a value the view ignores: all pass the board check and draw something slightly
different from what the step's notes say. The lesson's numbers (36, 4, 18, 1, 34, 6) must agree across the
population, the cull, the shift, the trend and the popups, by hand.

Why it matters. The teaching is in the numbers here. A popup that says "6 dark instead of 4" over a population that
shows 5 because a count was off by one teaches the learner to distrust the board.

Suggested change. Spec model: let a `ComponentEffect` registration take a cross validator, `Func<TAction, TTarget,
IEnumerable<string>>`, that the checker runs with the target component's spec, so `shift` and `cull` can say "give one
count per trait: 'moths' has 2 traits" and `pick` can say "'share' has 10 points". Where: `ComponentReferences` and the
checker in `src/AstraVisual/Validation`.

## 7. Nothing can sit inside or on top of something on purpose

Example. The bark is a habitat and the moths live on it; the clean design is a habitat component with populations on
it, but that is a deliberate overlap the linter flags and nothing groups, so the request folds the ground into the
population. The bird lands on the moths only during a move, which escapes the linter by accident. Round one's crowd
inside a membrane gap had the same shape.

Why it matters. Ecology is things in places: animals on a ground, cells in a tissue, molecules in an organelle. Folding
the place into each piece means every piece grows a `ground` field.

Suggested change. As in round one, an optional `in` (parent id) on `ComponentSpec` with `at` relative to the parent;
the linter treats a child inside its parent as intended and checks children only against siblings. Where:
`ComponentSpec`, `BoardGeometry.Measure` and `BoardLinter`.

## 8. The camera frames whole components only

Example. Step 5 would be stronger zoomed into a patch of bark with one pale moth and the bird; step 9 would zoom into one
Cc moth to show its yellow core. Today the camera frames the whole population.

Why it matters. Scale moves (population, individual, allele) are the structure of this lesson. Less severe than in the
cell lessons, since the dots are large enough to read at the population's size.

Suggested change. As in round one: let `camera` accept a rectangle as well as ids. Where: `StepSpec.Camera` and the
canvas camera.

## 9. The new pieces will not look hand drawn

Example. The bark ground, the population dots, the trend's axes and the Punnett grid are SVG drawn by the views with
`Outline.None`; beside the sketched counter and list they look clean and pasted on.

Why it matters. The look is the library's appeal, and the subject pieces are the biggest things on a biology board.

Suggested change. As in round one: an `Outline.Path` registration option, where the view supplies an SVG path for the
canvas to sketch with its rough stroke. Where: the `Outline` enum and the canvas outline drawing.

## Still standing but not felt in this lesson

Lines that carry no flow, lines bent only once, and the fixed ten colours (round one limitations 1, 8 and 9) all still
hold. This lesson draws no lines, and the trait colours (yellow, ink) are in the palette, so they are not ranked here.
They come back with circulation and the carbon cycle.

## What find_space and lint_board help with, and what they miss

What they help with.

- Laying out the eight boxes of this board. With `find_space` the AI can add the trend or the genotype population
  without guessing coordinates, and `lint_board` catches the common slips: a box past the 750 high canvas (the trend
  and the genotype population both end at 710, close to the edge), two boxes sharing a corner, a step with actions
  but no camera (a summary step like step 11 is easy to leave without one, which would show the whole board while it picks the list).
- Steps without a title, which the presentation outline needs.

What they miss for teaching boards.

- Step action views are not measured. Every popup, caption, banner and pointer in this lesson was placed by hand into
  reserved lanes, because a popup to the right of the moths lands on the bird and the counter, and a banner above them
  lands on the title. Neither tool sees any of that. Suggested change: `BoardGeometry.Measure` per step, adding each
  action view's box from its registration's default (maximum) size and its side or place, and `lint_board` warning "In
  step 4 the popup at 'moths' covers 'bird' and 'gen'"; `find_space` with an optional step to find room for a view.
- Move paths are not measured. The bird's move ends on the moths on purpose, but a move that ends past the canvas or
  outside the step's camera is just as silent. Suggested change: lint each `move` (and any action carrying a place) for
  a path inside the canvas and inside the box the camera frames.
- Deliberate overlaps cannot be declared. A crowd inside a cell, a single molecule in a membrane gap, a habitat under a
  population are warned about with the advice to move them apart, which would break the picture. Suggested change: an
  `in` parent (limitation 7), or until then an `over` field naming the component a box is meant to sit on, which the
  linter accepts.
- The overlap fix moves the later box to the nearest free place, which knows nothing about teaching layout: reading
  order left to right, the phenomenon beside its explanation, a free lane kept for the teacher's words. On this board
  it would happily put a new box in lane A. Suggested change: a `reserve` on the board (named empty rectangles for
  views) that `find_space` avoids, and that a step's popup can name as its place.
- What a view draws outside its box is invisible to both. Round one's membrane writes its channel names to the left of
  its box, which is why the glucose molecule had to be nudged. Suggested change: a registration can declare an overhang
  (left, top, right, bottom) that `Measure` adds to the box.
- Camera coverage is checked only for being present. A step whose actions are about `share` but whose camera leaves
  `share` out (easy to do in step 6) gets no warning. Suggested change: warn when an action's component is not in the
  step's camera, unless the step has no camera on purpose.
- Components that will only appear later (limitation 5) cannot be told apart from components present throughout, so an
  overlap between two things never on screen together is still a warning, and a reveal placed in an already used spot
  is not.

## Gaps found while building

What the round two biology builder could not do as asked, or did with a compromise, with where a fix would go.

- The `pick` descriptor does not name trend points. It lists punnett cells and the other round one parts but not the
  trend, and `Specs/Actions/Pick/` belongs to the shared pieces. The trend's descriptor says it can be picked, which
  an AI reading only the pick entry will miss. This is limitation 4 again; until the guide lists reacting components,
  whoever owns `pick` should add "points of a trend".
- Dark mode turns ink white, which inverts camouflage. The palette's ink is near white in dark mode, so a "dark" moth
  on darkened bark would stand out. On a ground the population draws ink in a near black made from `--av-paper`
  instead, so the lesson reads, but the same "ink" is then dark in the population and light in the Punnett square
  beside it. A real fix is a palette token that is dark in both themes (a `shadow` or `soot` colour) in the core
  stylesheet.
- The Punnett recessive cell matches the pale moths in hue, not shade. Cells fill with the palette's fill shade and
  dots use the strong shade, so the cc cell is pale yellow and the pale moths are deep yellow. Either the population
  could draw dots in fills (losing contrast on a ground) or a component could name a shade; neither is possible within
  the fixed palette without a core change.
- Continuing from the last shown mix only holds across consecutive shifts. A step without a shift goes back to the
  spec's counts, because effects end with their step (limitation 1); Previous from step 7 to step 6 tweens the mix
  backwards from 36 dark to 6, which reads correctly only because step 6 restates. Births after a cull only show when
  the very next step shifts.
- Tone also eases back when a step leaves it out. Going from a step with `tone 85` to one without fades the bark back
  over 1.5 seconds, so a forgotten restatement shows as the soot washing off rather than as a missing value. The checker
  cannot warn (limitation 1 and 6).
- Effects that remake the view restart its state. The shared `Fx` wrapper rebuilds its markup whenever appear, shake,
  bounce, strike, mark or move starts on the component, so an `appear` or `mark` on the moths in a tone step snaps the
  bark to its new tone without the transition, and in a cull step replays the hunt. Not a problem in this storyboard
  (the move is on the bird), but worth knowing; a fix is in `Fx` (re-key only the animated layer, not the content).
- A tone on a population without a ground passes the check and draws nothing. The registry knows the view reacts to
  `ToneTo` but not that it needs a field set; the same holds for cull counts beyond the population's traits and picks
  beyond the last trend point (limitation 6).
- The cull legend shows the outcome at once. "18 of 36" appears when the step starts rather than counting down with
  each peck; a count down would need the view's own timer to track the staggered CSS animations.
- Trend text can collide. An event's text sits beside its dashed mark at the top, and the reading sits above the last
  point; a point at the max under an event, or two events on neighbouring points with long texts, can overlap. Labels
  are capped at 8 characters but a dozen of them on a narrow trend still crowd; the descriptor asks for about 40 units
  of width per label.
- The ground and the trend are clean SVG, not hand drawn (limitation 9). The axes and the patch edge are bent by fixed
  nudges to look less ruled, but the canvas's rough stroke cannot be used from a view.
