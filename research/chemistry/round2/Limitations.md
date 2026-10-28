# Chemistry round two: what the library still cannot do

The limitations that still stand after round one and the core's new layout tools, re-ranked for the bonding lesson in
`Findings.md`, most blocking first. Each has a case from this lesson, why it matters, and a suggested change with
where it would go. The last section is about `find_space` and `lint_board`.

Round one's list is the starting point. Two of its items moved: views placed on a fixed side rose (this board is
dense, and the linter does not look at views), and nothing flowing along a line fell (the transfer action draws its
own motion). Two items are new: actions cannot see where things are, and a component cannot be absent until a step.

## 1. State does not carry from one step to the next

What. Effects last their step. The atom and equation views remember their last count or balance as a workaround, but
the board does not know about it, so the picture depends on the path the person took to reach a step.

Case. The transfer in step 3 turns the atoms into ions and the atom view keeps that, so steps 4 and 5 show ions. But
a reload on step 5 shows two neutral atoms beside a lattice of ions, and Previous from step 3 to step 2 would show ions
unless step 2 restates `count 11` and `count 17`. The move in step 4 snaps back when the step ends, so step 5 shows
the ions apart again just after the lesson said they pull together. The heat in step 10 must be restated in step 11.

Why it matters. Bonding is a story of state: atoms become ions, ions stay ions, the lattice stays a lattice. Each
restatement is one more thing the AI must remember, and each view that remembers on its own is one more way for
Previous to lie.

Change. Step model and board: let an action say `keep: true`, and have the board work out each step's effects by
running the kept effects of every earlier step in order, then the step's own. Previous, a jump and a reload then all
show the same picture, and the view level memory in the atom and equation can go. A `clear` action ends a kept effect.

## 2. A component cannot be absent until a step

What. Every component is on the board from step 1. hide only hides the words of pieces without an outline, and only
while its step plays, so a hidden thing must be hidden on every step before it shows.

Case. The comparison table reads "melts 801 C, -182 C" and "weak pulls" from step 1, and the rule callout says what
a covalent bond holds together, both in plain view while step 1 asks the learner why. The camera fades them but they
stay readable. The table has an outline, so hide cannot remove it at all.

Why it matters. A teaching board that shows the answer before the question teaches less. Predicting before seeing is
the strongest move in this lesson (which will melt first?), and the board gives it away.

Change. Spec model: an optional `from` (and `until`) step number on any component; the board does not draw it, its
outline or lines anchored on it outside those steps, the checker requires actions on it to fall inside them, and the
geometry still reserves its box so nothing else takes the place.

## 3. No timeline inside a step

What. Every action in a step starts at once.

Case. Step 4 wants the ions to pull together, then pulse, then the banner to name the pull; today all three start
together, so the words arrive before the motion they describe. Step 10 wants the heat to rise first and the popup to
come after the learner has seen the methane boil. The transfer action works round this by carrying its own order
(leave, cross, land, badges), but that order lives inside one piece and does not compose with the move, the pulse or
any view.

Why it matters. Bonding is cause then effect: the electron moves, so the charges appear, so the ions attract. Every
new piece that hard codes its own little timeline is a sign the step model should have one.

Change. Step model: an optional `after` in milliseconds on every action (0 to 10000), the board starting each action's
view or effect when the step's clock reaches it. Round one asked for the same; this lesson has three steps that need it.

## 4. Actions cannot see where things are

What. A step action builds its effects from its own fields only. A place in an action (move's `to` and `via`) is a
fixed board point the AI works out by hand, and an effect cannot learn where another component sits.

Case. Step 4's move ends at (220, 140), worked out from chlorine's place and the size of the sodium ion's shells. If
`find_space` or a person moves chlorine later, the move ends in the wrong place and nothing warns. The transfer cannot
fly the electron all the way to chlorine because it does not know where chlorine is, so it asks for a `side` and fades
out halfway.

Why it matters. Interactions between two components (an electron crossing, an ion approaching, a proton hopping in
acids, electrons in a wire) are most of chemistry, and every one of them needs the other component's place.

Change. Spec model and board: let a point field accept an anchor, a component id with an optional side (`"chlorine"`,
`{ "id": "chlorine", "side": "left" }`), resolved by the board from the measured layout; and let a step action's effect
factory receive the `BoardLayout` from `BoardGeometry`, so transfer can put the other atom's centre in its effects.

## 5. Step views go on one fixed side, unchecked

What. A popup goes right of its anchor, a caption below, a banner above, a point left, whatever is there.

Case. A popup at chlorine would land on the dot and cross diagram 100 units away; a popup at the comparison table or
the question callout would go off the canvas; a caption under the frozen box would too. The storyboard had to reserve
three empty lanes by hand and route every word through them, and the last step's summary hangs on the lattice, far from
the table it sums up.

Why it matters. The words are half of every step. On a board with eleven pieces the fixed side is wrong more often than
right, and the author only finds out by looking.

Change. Step model and board: `side: auto` on view actions, the board choosing the free side of the anchor from the
measured layout and the views already placed in that step, with the fixed sides kept as explicit choices.

## 6. A component still cannot really move

What. move slides a view and puts it back when the step ends; the canvas outline and lines stay put.

Case. Step 4 slides the sodium ion, which works only because the atom has no outline. An arrow labelled "attraction"
between the two ions would stay where it was, so the lesson has no arrow. The lattice and the particles box have
outlines and could not be moved at all.

Why it matters. Less than in round one's list, since this lesson's moving thing has no outline, but an ion that cannot
stay where it moved to is the same state problem as item 1.

Change. Canvas and core: a `MoveTo` the canvas understands (outline redrawn at the new place, lines re-anchored), kept
with item 1's `keep`.

## 7. A step cannot point at a part inside a component

What. pick tints parts by position; no view, mark or arrow can sit beside a part.

Case. Step 5's popup should sit beside ion 9, not beside the whole lattice. Step 3's caption should point at the cross
that arrived on chlorine. Step 8 would put "8" beside carbon's circle and "2" beside a hydrogen's; the dotcross pick
badge does it inside the view, which is why the request has a badge.

Why it matters. The part is the thing being taught; the whole component is the context.

Change. Round one's suggestion stands: anchors of the form `id#part`, views reporting the boxes of their parts, the
board placing views and marks beside a part's box.

## 8. Words around the pictures cannot write formulas

What. Popups, captions, banners, callouts and tables are plain text.

Case. The lattice draws `Na^+` with a raised plus and the equation draws Cl2 with a subscript, but the popups beside
them say "Na+", "Cl-" and "CH4". On one board the learner sees the same ion written two ways.

Why it matters. The difference between Cl2 and 2 Cl is the subject; prose that cannot write it undercuts the pictures.

Change. Sample level, still not built: a shared `Formula` renderer in `Specs/Shared` for `_` and `^` notation used by
every text view and action view, and descriptors that say so.

## 9. The camera cannot zoom into a region

What. The camera frames whole components.

Case. Step 5 would zoom onto one ion and its four neighbours; step 8 onto one overlap of the dot and cross diagram. Step
12 frames the question at the top right and the lattice at the bottom left, so its camera is nearly the whole board and
the text is small.

Why it matters. Moderate. Picks and badges carry the detail today.

Change. Step model: `camera` accepting a rectangle, as round one asked.

## 10. Nothing flows along a line

What. Lines are static.

Case. The textbook picture of ionic bonding is a curved arrow from sodium's electron to chlorine. The transfer action
draws the motion instead, so this lesson does not need the arrow; electrochemistry still does.

Change. As round one: a `flow` effect and dashed lines in the canvas.

## 11. The learner cannot answer

Case. Step 1 asks why; step 10 would be stronger as "predict which melts first" with the answer on the next press.

Change. Out of scope; a question callout and the next step stand in, as round one said.

## What find_space and lint_board help with, and what they miss

### What they help with

- Laying out a dense board. This board has eleven boxes in three rows with 40 unit gaps, the same gap `find_space`
  keeps, so adding a piece near another with `find_space` lands it consistently and `lint_board` catches a box nudged
  onto its neighbour or past the bottom edge (row three ends at 730 of 750).
- New pieces for free. The linter measures every component through its registration, so dotcross and lattice are
  measured by their size with no work in the pieces.
- Cameras. Every step here is about a few components; the camera warning stops the AI from leaving one out and showing
  the whole board.

### What they miss for teaching boards

- Step views. Popups, captions, banners, points and numbers are not measured, and on a teaching board they are where
  most collisions happen (item 5). Suggested change: give each view action a size estimate in its registration (from
  its text length and side), measure each step's views against the boxes and each other, and warn per step: "Step 3's
  popup at 'chlorine' lands on 'sharing'; use a caption or put it at another component."
- Places inside actions. A move's `to` and `via`, and how far a view draws out of its own box (the transfer's leaving
  electrons, an atom's badge), are not checked. A move of sodium to (300, 140) would end on top of chlorine without a
  warning. Suggested change: lint the end box of every move against the boxes of that step, and let a registration
  declare a margin a view draws into.
- Deliberate overlaps. A frame drawn around components, a crowd inside a cell, a tag or sticker placed on a card, a
  single molecule inside a membrane gap: each gives "wholly covers" or "overlap" warnings, and an AI told to fix every
  warning will pull the picture apart. Suggested change: a registration flag for pieces meant to hold others (frame,
  cell, membrane) and an optional `on` field naming the component a box is meant to sit on, both skipped by the overlap
  check.
- Room for words. `find_space` keeps 40 units clear on every side, but a teaching box needs more on the side its views
  go (260 or so to the right for a popup, 80 below for a caption). Suggested change: an optional `room` argument (side
  and depth) that the free place must also leave clear, or a `find_space` that reads the board's steps and keeps the
  sides already used by views on neighbouring components.
- Order of appearance. Neither tool can see that the comparison table shows the answer from step 1 (item 2). That
  needs the `from` field first; then the linter could warn when a step's words name something not yet on the board.
- Drafts. `lint_board` reads a saved board by id, while `check_board` takes JSON. Linting a whole rewrite means saving
  it first. Suggested change: let `lint_board` take JSON as `check_board` does.

## Gaps found while building

Written by the round two chemistry builder. Each is something the pieces in `Built.md` work around rather than solve.

### A. The pick action's own words do not name the new parts

`Specs/Actions/Pick/PickSpecDescriptor.cs` lists what pick picks in each component ("atoms of a molecule, shells of an
atom, ..."). It is a shared file this round could not edit, so it does not mention atoms of a dotcross or ions of a
lattice. The checker allows both, since both views react to Pick, and each component's own descriptor says what its
positions are and in what order. An AI that reads only the pick entry would not think of it. Change: add "atoms of a
dot and cross diagram, ions of a lattice (row by row from the top left)" to that list.

### B. Two target actions have no shared helper

`ComponentReferences` and `ComponentEffect` in `Specs/Shared` take one field, and `AddStepAction` takes one references
object and one effects object, so the transfer carries its own `TransferReferences` and `TransferEffects` that call
`IdIn` and `Applies` twice. Any later action with a giver and a taker (an anode and a cathode, a predator and its prey)
will repeat that. Change: a shared `ComponentPairReferences<TSpec>(first, second)` and
`ComponentPairEffects<TSpec>(first, firstEffect, second, secondEffect)`.

### C. The core `Side` enum cannot be read from JSON

`AstraVisual.Side` has no JSON converter, so a step action cannot use it as a field without its own converter, and a
property level converter on a nullable enum is not dependable under the source generator. The transfer uses a sample
enum `TransferSide` with the same four names. Change: give `Side` the lowercase converter in the core, so actions can
share it.

### D. A transfer's memory is the view's, not the board's

The atom keeps what a transfer left in the view, as it does for a count, and remembers what it had before each step
that transferred, so playing the same step again does not give a second electron. That covers Next and Previous
through the lesson in order. It does not cover jumping straight to step 5 after a reload: no transfer has played, so
the atoms are neutral. Item 1 of this file (state across steps) is the real fix; until then a lesson that may be
entered mid way should restate with `count` (sodium 10, chlorine 18) on the steps after the transfer, at the cost of
the other mark, which a count clears.

### E. An arrived cross cannot wear the giver's colour

The take is built from the transfer's own fields and cannot see the giving atom, so a cross that lands on chlorine
cannot be drawn in sodium's violet. It is drawn in ink, which still reads as "not chlorine's". Change: let an action's
effects read the referenced components (item 4), or add an optional `colour` to the transfer.

### F. Decorative lines do not follow motion

Two pieces draw static lines between things that move: the lattice's pull arrows (drawn only while the ions sit in
their places; under a heat the ions jiggle a pixel or two away from them) and the particles box's force ticks (a liquid
particle drifts 10 to 20 px, so its ticks float near it rather than on it). Both are faint or short enough to read, but
a tick that visibly detaches would teach the wrong thing. Change: none in the core; a view could move each tick with
the same CSS animation as its particle pair, at a cost in markup.

### G. The dot and cross circles had to grow

The request fixed the circle radius at 16 and its own example placed hydrogen 34 from carbon, where circles of 16 do not
meet. The view grows the radius up to 22 so the longest bond still overlaps by 4 units. Bonds longer than 40 still
float, and the validator does not check bond lengths. During a join the atoms stand outside the 100 by 100 drawing (up
to about 14 units at the storyboard's spacing), past the component's box; the linter does not see it, as with the
transfer's leaving electrons, which draw 33 units outside the atom. Both belong with "Places inside actions" above.

### H. Highlight on outline free pieces

Emphasize only changes the canvas outline, and both new components use `Outline.None`, so each view decides what a
highlight means: every dot and cross circle goes accent, and the lattice only accents its label so a pick on the same
step still stands out. An AI cannot tell from the guide which of these a highlight will do. Change: the guide could say
per component what Emphasize looks like, or the core could draw a soft accent box for outline free pieces.
