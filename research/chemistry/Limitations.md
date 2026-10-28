# Chemistry: what the library cannot do

Ranked by how much each one blocks good chemistry teaching, most blocking first. Each has a concrete case from the
stages in `Findings.md`, why it matters, and a suggested change with where it would go (the board, the canvas, the
spec model or the step model). The core is not to be changed in this round, so these are notes for a later one; the
requests in `Requests.md` work around the top two at the view level where they can.

## 1. No timeline inside a step

What. All of a step's actions start at once. There is no "after 800ms" and no "then", so a cause and its effect
cannot be shown in order inside one step.

Case. Stage 3, ionic bonding: the electron should leave sodium, arrive at chlorine, and only then should the two
charge badges appear. Stage 6, balancing: the coefficient should pop in first and the tally recount after, so the
learner sees the count follow the change. Stage 8: a particle box should heat first and the collision count rise
after. Today every one of these is either shown all at once or split across two steps, which doubles the step count
and breaks the "one idea per step" rhythm.

Why it matters. Chemistry is a subject of mechanisms: this happens, so that happens. Ordering is the content.

Change. In the step model, give every `StepActionSpec` an optional `after` in milliseconds (0 to 10000). The board
starts that action's view or effect when the step's clock reaches it; effects that have not started are simply not
in the component's active list. Validation stays as is. This is the cheapest change with the largest teaching gain,
because the views already animate on start.

## 2. Effects do not carry from one step to the next

What. An effect is on only while its step plays. A count, a balance, a heat or an ion's charge is gone on the next
step unless the step restates it.

Case. The mockup lesson balances the equation in step 6 and must repeat `balance [1, 2, 1, 2]` in steps 7, 8 and 9
or the equation snaps back to unbalanced. Stage 1 and 3: sodium turned into Na+ loses its charge on the next step.
Stage 5: a box melted in one step is a solid again in the next.

Why it matters. A lesson builds state. Restating it works but it is error prone for the AI writing the board, and a
missed restatement teaches the wrong thing (the equation looks unbalanced again).

Change. In the step model, let an action say `keep: true`; the board keeps that effect active on later steps until
another action on the same component replaces it or a step applies a `clear`. Alternatively, mark effect kinds as
sticky in their registration. The requests ask the equation and atom views to remember their last value as a
workaround; that breaks when a person jumps back to an earlier step, which a real fix in the board would not.

## 3. Nothing can flow along a line

What. Lines are straight or bent once, solid, with one head, and nothing moves along them. No dashes, no marching
dots, no label at an end.

Case. Stage 11, the galvanic cell: electrons must be seen going from anode to cathode along the wire; this one
picture is the lesson, and a static arrow labelled "electrons" does not teach direction the way a moving one does.
Stage 7, the conversion ladder: the eye should run along each arrow as its factor is applied. Stage 5: heat flowing
in through the wall of a box.

Why it matters. Direction and flow are what arrows mean in chemistry (electrons, protons, heat, equilibrium shift).

Change. In the canvas, teach the line renderer a `Flow` effect (direction forward or back, speed) drawn as dashes
with an animated dash offset, and a `dash` field on the line spec for static dashed lines. In the core, let a line
component's view react to effects so a `flow` step action can apply it. The sample cannot do this alone because the
canvas owns the line.

## 4. A component cannot move

What. Place and size are fixed per board. A view can slide itself with a CSS transform while an effect is on, but
the outline stays and lines do not follow.

Case. Stage 6: the most convincing picture of conservation is the four reactant molecules rearranging into the
product molecules, atoms sliding to their new partners. Stage 3: an electron crossing between two atom components.
Stage 11: ions crossing the salt bridge. Each of these must today be drawn inside one component (one molecule view
holding both sides), which fights the one piece per idea layout.

Why it matters. Rearrangement is the definition of a chemical reaction; showing it beats stating it.

Change. In the core effect set, add a `MoveTo(Point)` effect the canvas understands: the canvas redraws the outline
at the new place over a transition and re-anchors lines, and the board applies it from a `move` step action. With
limitation 2 fixed, a move could also be kept.

## 5. A step cannot address a part inside a component

What. Anchors are component ids. pick can tint parts by position, but no view can be placed beside a part, no mark
can sit on a part, and nothing inside a component can appear on a chosen step.

Case. Stage 12, mechanisms: a curly arrow from a lone pair on one atom to a bond on another, appearing on the step
that explains it, with a popup beside that atom. Stage 4: a popup at the lone pair of ammonia. Stage 6: a number
badge on one term of the equation.

Why it matters. Mechanisms are taught one arrow at a time, beside the atom it concerns. A whole component popup is
too coarse.

Change. In the spec model, allow an anchor of the form `id#part` (a component id plus a part name or position). In
the view contract, let a view report the rectangles of its parts (the molecule reports its atoms, the equation its
terms). In the board, place action views and marks beside that rectangle instead of the whole box. A `push` step
action (from part, to part) drawing a curly arrow in the molecule would then follow at the sample level.

## 6. Formulas in text pieces have no subscripts or superscripts

What. card, note, callout, text, popup, caption and banner render plain text. Every chemical formula in them reads
as CH4 and SO4 2- rather than with its subscripts.

Case. Every popup and caption in the mockup lesson. The tally in the equation request draws its own subscripts, but
the words around it cannot.

Why it matters. Learners are taught that the small numbers matter; prose that cannot write them undercuts the
lesson, and the AI will try LaTeX, which is not supported.

Change. Sample level, no core change: a shared `Formula` renderer in `Specs/Shared` that turns `H_2O`, `Na^+` and
`CO_2` into subscript and superscript spans, used by every text bearing view and action view. The descriptors should
then say that text accepts that notation. This is the least blocking item but the most frequent.

## 7. The camera cannot zoom into a region

What. The camera frames whole components; it cannot zoom to a rectangle, to a scale, or into part of one piece.

Case. Stage 2: show a periodic table slice, then zoom to one group. Stage 12: a large molecule, then the functional
group. The workaround is to draw the group as separate components inside a frame and camera the frame.

Why it matters. Zooming from the whole to the part is how a teacher directs attention on a board; without it the
board author must duplicate the part as its own component.

Change. In the step model, let `camera` accept either ids or a rectangle `{ x, y, width, height }`; the canvas
already fits a rectangle when it frames ids, so the change is small.

## 8. A table picks rows only

What. pick on a table tints rows by position; there is no way to pick a column or a cell.

Case. Stage 2: picking a group (a column) of a periodic table slice, or one element (a cell).

Why it matters. Groups are the point of the periodic table; periods are the lesser pattern.

Change. Sample level: extend the `Pick` effect with an optional axis (rows, columns, cells) or accept positions as
`row:column` strings, and teach the table view to read them. No core change.

## 9. No 3D

What. Views are HTML and SVG; there is no 3D view and the camera does not orbit.

Case. Stage 4, VSEPR shapes. Stage 12, stereochemistry.

Why it matters. Less than it seems. Textbooks and exams use wedge and dash on paper; the molecule request supports
both, and a learner who reads wedge and dash is ahead of one who only watched a spinning model.

Change. None in the core. A later sample piece could draw a ball and stick model projected from 3D coordinates and
rotate it with a timer while a step plays, since a view can run timers.

## 10. One colour per component and a fixed palette

What. A component has one palette colour out of ten and no white.

Case. Element colours (CPK uses white for hydrogen; the molecule request uses gray). A pH strip gradient from red
through green to blue (Stage 10) cannot be a progress bar. The tally's red and green inside the equation.

Why it matters. Little. Views may use any palette entry per part, as the molecule and equation requests do, so only
true gradients and white are out.

Change. None needed now. If a pH strip is wanted later, it is a sample component with its own gradient.

## 11. The learner cannot answer

What. Steps are watched, not answered; the only input is drawing on the board and double click editing.

Case. Stage 6: "what coefficient fixes hydrogen?" before the reveal. Stage 1: "how many electrons in the outer
shell?"

Why it matters. Predicting before seeing is the strongest learning move in chemistry. The pattern today is a
question callout on one step and the answer on the next, which works and keeps the library simple.

Change. Out of scope for the library. If ever wanted, a step model `ask` with choices and a board that waits.

## Gaps found while building

Found while building the eight pieces in `Built.md`. None stopped a piece; each is a place where the build had to go
round something.

### A. Razor keeps the SVG text tag for itself

What. Razor treats `<text>` as its own marker and refuses one with attributes, so a view cannot write an SVG text
element in markup. The molecule, atom and profile write their texts through a small helper
(`Specs/Components/Molecule/SvgText.cs`) that emits the element as a markup string. Markup strings carry no scoped
CSS attribute, so those views style their texts with `::deep` rules.

Why it matters. Every SVG piece with words hits it. The helper works, but it belongs in `Specs/Shared/` where all
subjects can use it, and the `::deep` rules are a trap for the next builder who writes `.symbol { }` and sees nothing
happen.

Change. Sample level: move the helper to `Shared/` in the next round and note the `::deep` rule in the brief.

### B. The count action's own words say "only a counter"

What. The atom reacts to CountTo, so the board checker accepts `count` on an atom and the atom's descriptor says a
step can count its electrons. The `count` action's descriptor lives in the shared registration, which this round
could not change, so the guide's entry for `count` still says it is only for a counter.

Why it matters. An AI reading only the actions list may not try `count` on an atom. The atom's own entry does say so.

Change. Sample level: reword the count descriptor to "a counter, or the electrons of an atom".

### C. Values a step sets do not outlive the step, so two views remember them

What. Effects are per step. The equation keeps its last balanced coefficients and the atom its last counted
electrons in the view, so later steps need not restate them. A board reload on a later step shows the spec's values
again until a step restates them. The heat's state and the catalysed path do revert when their step ends, as the
requests expected.

Why it matters. A lesson that opens on step 7 after a reload shows the unbalanced equation until step 7's own
balance runs; the storyboard restates the balance on every later step for this reason, which remains the safe habit.

Change. Core level, the second entry above: a step could carry forward the effects of earlier steps, or a component
could take a per step value in its spec.

### D. A step cannot address a part inside a component beyond a position

What. Pick reaches atoms of a molecule, terms of an equation, shells of an atom and five named parts of a profile,
all by position. It cannot pick a bond or a lone pair of a molecule, or a tally row of an equation; a bond is only
marked when both its atoms are picked.

Why it matters. Stage 12 wants to point at a bond that breaks. Picking both its atoms is a fair stand in.

Change. Sample level: a second pick like action with a kind (atoms, bonds) once the core lets an action say which
family of parts it means.

### E. A gas is a set of independent paths

What. The particles box runs each gas particle along a bouncing path the browser animates, so nothing crosses the
Blazor circuit. The particles therefore never collide with each other, and each path closes with a straight run back
to its start.

Why it matters. Collisions between particles are the heart of Stage 8's rate picture. The box still shows faster,
wider motion with heat, which carries the idea; a true collision picture would need a C# timer at 20 frames per
second sending every position, which the brief asked to avoid where motion is decorative.

Change. None now. If a collision picture is wanted, a dedicated piece with a few particles and a timer.

### F. The profile squeezes tall pictures

What. A profile's levels are percents of the plot height. When the barrier minus a negative delta is more than 78
percent of the plot, the picture is scaled down to fit, so two profiles with different spans are not on the same
scale.

Why it matters. Comparing an exothermic and an endothermic profile side by side is slightly off scale when one is
tall. Keeping values modest (barrier up to 50, delta within 40) keeps both at scale 1.

Change. None needed; the descriptor could mention the safe ranges in a later round.
