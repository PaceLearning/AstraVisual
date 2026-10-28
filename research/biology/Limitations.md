# Biology on AstraVisual boards: limitations

What the library cannot do that biology teaching needs, ranked by how much it blocks good teaching. Each has an
example from the stages in `Findings.md`, why it matters, and a suggested change with where it would go. The core
(`src/AstraVisual`) is off limits in this round, so each entry also says what the sample can do meanwhile.

## 1. Nothing flows along a line

Example. Stage 11, circulation: the vessels are arrows from the body to the right atrium, from the right ventricle to
the lungs, and so on. A learner needs to see blood go along them. Stage 10, the carbon cycle: a loop of arrows between
air, plant, animal and soil with carbon going round. Stage 11, the nerve: an impulse running along the axon line.

Why it matters. Lines are the natural way to draw vessels, axons, food chains and cycles, and in every one of them the
teaching is "something travels along this". Lines are drawn by the canvas, so a view cannot animate them, and a line
has no view beyond its label. The `move` request works around it by sliding a particle cluster along `via` points that
retrace the line, but the board author has to write the path twice (once as the line, once as via points) and keep
them in step by hand.

Suggested change. A `Flow` effect for line components, handled by the canvas: when a line has it, the canvas draws a
marching dash pattern or a dot sliding from `from` to `to` through `via` in the line's colour, at a speed and
direction from the effect. Where: `src/AstraVisual.Canvas` line drawing (an animated dash offset on the line's path),
plus the core's effect delivery, which today reaches component views only, so that effects can apply to lines the
canvas draws. A `flow` step action in the sample would then be a two line registration.

## 2. Effects do not carry over to the next step

Example. Stage 8, the Punnett square fills one cell per step; every step must pick all the cells so far ([1], then
[1, 2], then [1, 2, 3]). Stage 5, replication: once the ladder is unzipped it must stay unzipped while the copies
appear, so every later step repeats the `unzip`. Stage 9, evolution: the mix shifted in step 3 must still be shifted in
steps 4 and 5, so each step restates it, and the recolouring animation runs again from the spec's counts rather than
from the previous mix. In the membrane lesson, the oxygen clouds snap back to 12 and 2 when the camera moves on.

Why it matters. Biology is cumulative: a process builds a state and the next step builds on it. Restating is tedious
for the author and the AI, and worse, effects that animate (count, shift, move, unzip) replay from the spec value, so
the learner sees things jump back and redo rather than continue. There is no way to say "and leave it like that".

Suggested change. A `keep` flag on a step action (or `carry` on a step) in the step model: a kept effect stays applied
on later steps until another action on the same component replaces it or a `clear` action removes it. Where:
`src/AstraVisual/Specs/StepSpec.cs` and `StepActionSpec.cs` (the flag), and the board's step player where it resolves
the effects of the current step, which would union kept effects from earlier steps. Views need no change. Meanwhile:
restate, and let animated views start from their last shown value when the same effect starts again (the particles
and population views in `Requests.md` do this by remembering the last tweened value).

## 3. No timeline inside a step

Example. Stage 6, translation: the ribosome should read codon 1, then codon 2, then codon 3, with the amino acid chain
growing after each, in one flowing step; today each codon is its own step and the learner presses next three times for
one idea. Stage 7, mitosis: a cell cannot play its phases in sequence. Stage 11: the heart should beat on a loop (fill,
squeeze, fill) and a nerve impulse should fire, pass the synapse, and then the next neuron fire, in that order.

Why it matters. A process has an order inside it. A step is one moment, and all its actions start at once. Teachers
split processes into steps, which is right for the big beats, but the small beats inside one idea need to happen one
after another without a click, or the learner cannot tell cause from effect.

Suggested change. An optional `after` (seconds, decimal) on every step action in `StepActionSpec`, and an optional
`loop` (seconds) on a step so a step replays its actions on a cycle until the person presses next. Where: the core
step model and the step player (scheduling actions by `after`, re-running the step on `loop`). Meanwhile: a view can
sequence inside itself with a C# timer (the dna view could stagger its rungs opening; the particles view could stagger
dots), and the `seconds` field on `move` lets a board author stagger by giving later movers a longer path.

## 4. A step action's view cannot point at a place, only at a component's side

Example. Stage 1: six organelles need six labels; six popups all stack down the right side of the cell, far from the
parts they name. Stage 11: "left ventricle" wants a label on the lower left chamber, not a box beside the whole heart.

Why it matters. Labelling parts of a picture is half of biology teaching. The `cell`, `membrane` and `dna` requests
draw their own part labels to get around it, but any component drawn from simpler pieces, and any question like "what
is this?" pointing into a picture, has no way to aim.

Suggested change. Let an action's `at` anchor accept a place `{ "x": 40, "y": 40 }` as lines already do, and an
optional `offset` on an anchor, so a `point` or `caption` can sit at a spot inside a component. Where: the core
`Anchor` type in `src/AstraVisual/Specs/Anchor.cs` is already a component id or a place for lines; the step action
placement (`SpecPlace`) in the sample's Shared and the board's layout of action views would need to resolve a place as
well as a component box.

## 5. The camera cannot zoom to a part or follow a mover

Example. Stage 4: "the DNA lives in the nucleus" wants the camera to zoom into the nucleus of the cell component, which
is one component, so the camera can only frame the whole cell. Stage 11: a nerve impulse travelling along a long axon
would be followed by the camera in a textbook animation. Stage 3: zoom into the chloroplast, then out to the cell.

Why it matters. Scale is a biology idea in itself (cell, organelle, molecule), and zooming in and out is how a teacher
shows it. Today the only zoom is to a set of components, so the workaround is a separate, bigger drawing of the part
beside the cell, which breaks the sense that it is the same thing closer up.

Suggested change. Let `camera` accept a rectangle `{ "x", "y", "width", "height" }` as well as ids, and let a
component view expose named regions (the cell's organelle boxes) so `camera: ["plant.nucleus"]` frames a part. Where:
`StepSpec.Camera` in the core and the canvas camera, which already fits a union of boxes and would fit one more.

## 6. A component cannot contain other components

Example. Stage 3: particles of CO2 should move into the chloroplast inside the plant cell; the chloroplast is a drawing
inside the cell view, not a component, so the particle can only be aimed at a hand computed point. Stage 7: a filmstrip
of five cells with their labels and arrows cannot be moved as one. A `frame` draws a box around things but groups
nothing.

Why it matters. Biology pictures nest: molecules in organelles in cells in tissues. Without nesting, every inner
position is absolute and every rearrangement of the outer thing is a rewrite of all the inner positions, and a `move`
of the outer thing leaves the inner things behind.

Suggested change. An optional `in` (parent id) on `ComponentSpec`, with `at` then relative to the parent's top left,
so the board lays children out inside parents, the camera on a parent frames its children, and a visual move of the
parent carries them. Where: `src/AstraVisual/Specs/ComponentSpec.cs` and the board geometry in
`src/AstraVisual/Layout/BoardGeometry.cs`.

## 7. A view cannot give the canvas a shape to sketch

Example. Every component in `Requests.md` (cell, membrane, particles, dna, punnett, population) is `Outline.None` and
draws its own shape in SVG, so none of them gets the rough, hand drawn outline the rest of the board has; a cell drawn
with a clean SVG ellipse looks pasted on next to a sketched card.

Why it matters. The whole appeal of the library is the hand drawn look. The more biology pieces are built, the more of
the board is clean vector art, and the pieces that matter most (the cell) are the ones that look least like the board.

Suggested change. An `Outline.Path` option at registration, where the view (or the registration) supplies an SVG path
in box coordinates for the canvas to sketch with its rough stroke, the way it sketches rectangles and ellipses. Where:
the `Outline` enum in `src/AstraVisual/Registration` and the outline drawing in `src/AstraVisual.Canvas`. A cell would
then draw only its organelles and let the canvas sketch the blob.

## 8. Lines are straight or bent once, with one head, and do not follow a move

Example. Stage 11: vessels that curve around the heart; a loop of the circulatory system. Stage 10: a food web with
two arrows between the same pair (grass to rabbit, rabbit's droppings to soil) that overlap. Stage 6: a `tag` ribosome
moved along the mRNA leaves the arrow that pointed at it behind.

Why it matters. Biology diagrams are curvy and loopy: cycles, vessels, loops of DNA. One bend per line and no dashes
means every cycle is a polygon and every "loose" relation (a dashed arrow for "influences") looks the same as a hard
one.

Suggested change. `via` as a list of points with a smooth curve through them, and a `dash` field on line specs, both
in the canvas line drawing; and the canvas re-anchoring a line's end to a component's visual position while a `MoveTo`
is on, which needs the canvas to know about that effect. Where: the sample's line specs and `src/AstraVisual.Canvas`.

## 9. Ten colours, one per component

Example. Stage 4: bases need four colours inside one component; stage 9: a population needs a colour per trait; stage
1: organelles each have a textbook colour. The requests get around it by hard coding palette colours per part inside
each view, which is fine, but a board author cannot say "make the nucleus blue".

Why it matters. Minor for teaching, since the conventions (A green, T red, nucleus violet) are a feature, not a limit.
It only blocks an author who wants a colour per part for a reason of their own.

Suggested change. None needed in the core; piece builders should document the fixed colours per part in the descriptor
so the AI knows what the learner will see.

## 10. No way to write a formula or a subscript in a text component

Example. Stage 3: C6H12O6 and 6CO2 and 6H2O in the equation; stage 2: Na+ and K+.

Why it matters. Small, but every chemistry crossing in biology hits it, and "C6H12O6" written flat is a mistake a
teacher would mark.

Suggested change. Not a core change: let the sample's `text` (and `caption`, `popup`) view read a tiny markup, such as
`_6` for a subscript and `^+` for a superscript, and render it with `sub` and `sup`. Where:
`samples/AstraVisual.Sample/Specs/Components/Text/TextView.razor` and the action views.

## Gaps found while building

Things the builder could not do as requested, found while building the pieces in `Built.md`.

- A view cannot know its box's pixel size, only the spec's size, so every drawing uses the spec size (or the default)
  as its SVG viewBox. That works because the board scales the box with the camera, but a piece whose look should
  depend on the length of a text (the cell's labels) has to estimate text width from the character count, and a long
  label near an edge is clamped into the box rather than measured.
- An SVG `text` element written directly inside a Razor code block (`@if`, `@foreach`) is read as Razor's own `<text>`
  tag and refused with RZ1023. Every such element in the sample is wrapped in a `<g>`. Worth a note in the brief for
  the next builder.
- The core guide writes a nested record's type by its C# name (a membrane channel shows as "a list, each
  MembraneChannel"), so the descriptor's field text has to spell out the shape of each item itself. A `Field` on a
  nested record's own property is not possible.
- A value carrying effect such as `CountTo` has no validator of its own, so a `count` of 200 on a crowd is accepted
  by the board check; the view caps what it draws at 40. The same goes for `pick` positions beyond the number of parts,
  which are accepted and ignored.
- The `move` action moves the component's words, not any canvas outline, which is why every biology component is
  `Outline.None` and draws its own shape; none of them gets the board's rough sketched stroke (limitation 7 above).
- Mitosis phases are one `phase` per `cell` component; the chromosomes are drawn in that state and the nuclear
  envelope is left out from metaphase on, but there is no spindle and no way to play the phases in one component.
