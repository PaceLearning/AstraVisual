# Biology on AstraVisual boards: requests

The pieces biology teaching needs that the sample does not have, most important first. Each is a folder under
`samples/AstraVisual.Sample/Specs/Components/<Name>/` or `Specs/Actions/<Name>/` plus an effect record in
`Specs/Effects/` where one is named, following the conventions in the brief. The stage numbers refer to
`Findings.md`.

Two cross cutting points first:

- Every component below extends `EffectsView<TSpec>` and wraps its markup in `<Fx>`, so pulse, shake, bounce, appear,
  blink, strike, mark and glow come free. Only the extra effects are listed under "reacts to".
- Every component below draws its own shape in SVG with `Outline.None`, because its picture is not a box and because
  a visual move must not leave a canvas outline behind. Hand drawn feel: slightly irregular paths (a few control
  points nudged by a fixed amount, not random, so nothing jitters on re-render), 2px strokes in the component's
  palette colour, fills from `--av-palette-<colour>-fill`.

## 1. move (step action, applies the effect MoveTo)

For teaching. Slides a component from where it sits to another place while the step plays, optionally through bends,
optionally repeating. This is how a board shows a molecule crossing a membrane, blood going round a loop, a carbon atom
going round a cycle, a ribosome walking a strand, a signal running along an axon. It is the one piece that turns the
library from "diagram with highlights" into "process".

Fields.

- `component` (string, required): the id of the component that moves.
- `to` ({ x, y }, required): where the component's top left corner ends up, in board units, inside the canvas.
- `via` (list of { x, y }, optional, at most 6): points the path bends through, in order, before reaching `to`.
- `seconds` (number, optional, 0.3 to 10, default 1.6): how long one trip takes.
- `repeat` (bool, optional, default false): play the trip again and again while the step plays, snapping back to the
  start each time (a shuttle through a channel, blood round a loop where `to` equals the start).

Validator. `component` present; `to` present; `via` at most 6 points; `seconds` in range. The registry already rejects
the action on a component whose view does not react to `MoveTo`.

Effect. `public sealed record MoveTo(Point To, IReadOnlyList<Point> Via, double Seconds, bool Repeat) : Effect;` in
`Specs/Effects/MoveTo.cs`, registered with `services.AddEffect<MoveTo>()`. The action uses `ComponentReferences` and
`ComponentEffect`, like `count`.

How it looks. The view builds an SVG path string relative to its own box ("M 0 0 L dx1 dy1 ... L dxN dyN", each point
minus `Spec.At`) and sets inline `offset-path: path("...")`, `offset-rotate: 0deg`, and an animation of
`offset-distance` from 0% to 100% over `Seconds`, ease in out, iteration count 1 or infinite. When the effect is gone
the inline style is removed and the view is back where its spec says, with no transition. `@key` on the moving box
changes when a new `MoveTo` starts so the animation restarts. Motion path is supported in current browsers; the
fallback for a straight move with no `via` can be a plain `translate` transition.

Which views react. `particles` (below), `sticker`, `icon`, `tag`, `text`, `person`, `note`: all `Outline.None`. Not
`card`, `circle` or anything with a canvas outline, which would stay behind. Lines anchored to a moved component do not
follow; the request accepts that.

Example.

```json
{ "do": "move", "component": "glucose", "to": { "x": 720, "y": 235 } }
{ "do": "move", "component": "blood", "to": { "x": 100, "y": 400 }, "via": [ { "x": 100, "y": 100 }, { "x": 500, "y": 100 }, { "x": 500, "y": 400 } ], "seconds": 4, "repeat": true }
```

Stages. 2, 3, 6, 10, 11.

## 2. cell (component)

For teaching. The first picture in any biology course and the one a learner comes back to in energy, genetics and
division: a cell with its organelles in fixed places, each with a name, that a step can pick out one at a time.

Fields.

- `kind` (enum: animal, plant, bacterium; required).
- `parts` (list of enum names, required, 1 to 12, no repeats): which organelles are drawn, in the order a `pick`
  counts them. Catalogue: membrane, wall, cytoplasm, nucleus, dna, nucleolus, mitochondrion, chloroplast, ribosome, er,
  golgi, vacuole, lysosome, flagellum. Validator: wall, chloroplast and vacuole only for plant (vacuole allowed small
  for animal); nucleus, er, golgi, mitochondrion, chloroplast and lysosome not for bacterium; flagellum only for
  bacterium; dna for any kind (drawn inside the nucleus, or as a loop in a bacterium).
- `named` (bool, optional, default false): show every part's label all the time; otherwise a label shows only while
  its part is picked.
- `label` (string, optional, at most 40): under the cell, such as "animal cell".
- `phase` (enum, optional: interphase, prophase, metaphase, anaphase, telophase): draws the chromosomes in that state
  of mitosis inside the cell (interphase: a tangle; prophase: four X shapes; metaphase: X shapes in a line across the
  middle; anaphase: halves pulled to the two ends; telophase: two nuclei and a pinch in the membrane). A second pass if
  time is short; everything else does not depend on it.

Default size 360 by 300. A bacterium looks right at 240 by 140.

How it looks. Animal: a soft blob (an ellipse with four control points nudged) in the component's colour, pale fill.
Plant: a rounded rectangle, with a second, thicker line outside it when wall is listed. Bacterium: a capsule, with a
tail when flagellum is listed. Organelles in fixed positions scaled to the box, each with its own textbook tint from
the palette regardless of the cell's colour: nucleus violet (a big circle, upper left of centre, with a darker dot for
the nucleolus), mitochondrion orange (two bean shapes with inner folds), chloroplast green (two or three ovals with
stacked discs), ribosome ink (a scatter of small dots), er teal (wavy ribbons beside the nucleus), golgi pink (a stack of
curved slabs), vacuole blue (a large pale shape filling the plant cell's centre, small in an animal cell), lysosome
red (small circles), dna violet (a squiggle inside the nucleus or a loop in a bacterium), membrane and cytoplasm are the
edge and the fill themselves. Labels in the hand font, 13px, muted, beside each part with a short leader line, placed
outward from the centre so they do not overlap at the default size. Picked parts: full fill colour, 2.5px stroke, label
shown in the foreground colour; everything else drops to 45% opacity. Emphasized: the cell's own edge in the accent
colour.

Reacts to. `Pick` (positions index `parts` from 1). Not `MoveTo`.

Example.

```json
{ "type": "cell", "id": "plant", "at": { "x": 520, "y": 80 }, "kind": "plant", "parts": [ "wall", "membrane", "nucleus", "chloroplast", "mitochondrion", "vacuole", "ribosome" ], "label": "a leaf cell", "colour": "green" }
```

Stages. 1, 3, 4, 7.

## 3. particles (component)

For teaching. A crowd of small things of one kind: molecules of oxygen, water, glucose, sodium ions, carbon atoms,
blood cells, neurotransmitter. A count that a step can change makes a gradient and its evening out visible; a cluster
that a step can move makes transport, circulation and cycles visible. A count of 1 is a single molecule.

Fields.

- `count` (int, required, 1 to 40): how many are drawn.
- `shape` (enum: dot, ion, molecule; optional, default dot). Dot is a filled circle; ion is a circle with the `charge`
  written in it; molecule is a little cluster of three touching circles.
- `charge` (string, optional, at most 3, such as "+", "-", "2+"): shown inside an ion.
- `label` (string, optional, at most 24): under the crowd, such as "oxygen".
- `still` (bool, optional, default false): turn off the idle drift.

Default size 160 by 100.

How it looks. Circles of about 14 units across (ions 18, molecules three of 10), filled with the component's palette
colour and a 1.5px darker edge, scattered inside the box at deterministic positions (a hash of the id and the index
seeds them, so the same board always looks the same and re-rendering never reshuffles). An idle drift: each circle
drifts a few pixels on a slow CSS keyframe with a different delay per index, so a crowd never looks frozen, since the
whole point of diffusion is that they are always moving. Label in the hand font, muted, centred under the box.
Emphasized: edges in the accent colour.

Reacts to. `CountTo` (the existing `count` action): the view tweens from the current count to the new one with the
shared `Tween`; circles above the shown count fade and shrink out, new ones pop in, so a step can even out two clouds
by counting one down and the other up. `MoveTo` (request 1): the whole crowd slides. Both at once is allowed.

Example.

```json
{ "type": "particles", "id": "o2out", "at": { "x": 240, "y": 100 }, "size": { "width": 240, "height": 110 }, "count": 12, "label": "oxygen", "colour": "red" }
{ "type": "particles", "id": "naone", "at": { "x": 730, "y": 415 }, "size": { "width": 50, "height": 50 }, "count": 1, "shape": "ion", "charge": "+", "colour": "violet" }
```

Stages. 2, 3, 10, 11.

## 4. membrane (component)

For teaching. The phospholipid bilayer as a wall between two sides, with channels and pumps in it that a step can open.
It is the backdrop of the transport lesson and of every "in or out of the cell" picture in energy and nerves.

Fields.

- `direction` (enum: vertical, horizontal; optional, default vertical): which way the wall runs.
- `channels` (list of { `kind`: enum channel, pump, carrier; `label`: string at most 24 }, optional, at most 4): the
  proteins set into the wall, in the order a `pick` counts them.
- `label` (string, optional, at most 40): at the start of the wall (top for vertical), such as "cell membrane".

Default size 80 by 400 for vertical, 400 by 80 for horizontal.

Fixed geometry, promised so a board can aim a `move` through a gap: the channels sit evenly along the length, channel
i of n centred at the start plus i / (n + 1) of the length, each taking a 40 unit gap. For a vertical membrane at y 80
with height 540 and two channels the gaps are centred at y 260 and y 440.

How it looks. Two rows of phospholipids along the length: a round head (about 10 units, filled with the component's
palette colour, yellow by convention) on each outer face and two short wavy tails pointing to the middle, so the middle
is a pale stripe of tails. Each channel interrupts the rows: two rounded slabs facing each other across the gap in
teal for a channel, violet for a pump with a small "ATP" tag at its inner end, blue for a carrier. A channel's label
sits on the outside face (left for vertical, above for horizontal) beside its slabs in the hand font, muted. Picked
channels: slabs filled in their colour, the gap filled with the accent soft colour, so the door looks open. Emphasized:
heads outlined in the accent colour.

Reacts to. `Pick` (positions index `channels` from 1).

Example.

```json
{ "type": "membrane", "id": "membrane", "at": { "x": 600, "y": 80 }, "size": { "width": 80, "height": 540 }, "colour": "yellow", "channels": [ { "kind": "channel", "label": "glucose channel" }, { "kind": "pump", "label": "sodium pump" } ] }
```

Stages. 2, 3, 11.

## 5. dna (component)

For teaching. The ladder picture of DNA with real bases a learner can read: pairing, the order as information, the
template for replication, the T to U change in RNA, codons for translation. A flat ladder, not a helix, because a
learner must read the letters; the twist is a sentence, not a picture.

Fields.

- `sequence` (string, required, 1 to 24 characters): the top strand, letters A C G T, or A C G U when kind is rna.
  Validator: only those letters, no T in rna, no U in dna.
- `kind` (enum: dna, rna; optional, default dna). DNA draws two rails with the complement filled in; RNA draws one rail.
- `show` (enum: both, top; optional, default both; dna only): top draws the top strand and empty rung stubs, for the
  "what pairs with this?" step.
- `codons` (bool, optional, default false): groups bases in threes with a small gap and a codon number under each group.
- `label` (string, optional, at most 40): under the ladder, such as "a gene".

Default size 420 by 110, about 34 units per base; a board should size the box to 34 times the length plus 20.

How it looks. Two rails (one for rna) as slightly wavy lines in the component's colour, with 5' and 3' written at the
rail ends in small muted text (3' and 5' on the bottom rail, reversed). Each base is a short rounded bar from the rail
to the middle, coloured by base and the same colour everywhere in the library: A green, T red, U red, C blue, G orange,
with the letter in it in the hand font. Paired bases meet in the middle with a 2px gap. With show top the lower bars are
dotted outlines with no letter. Codon groups separated by a 10 unit gap with "1", "2", "3" under. Picked rungs: bars at
full strength, slightly taller, letter bold; others at 50% opacity. Emphasized: rails in the accent colour.

Reacts to. `Pick` (positions index bases from 1 at the left). `Unzip` (request 6): bases from `From` to the end part,
the top rail and its bars translate up by 18 units and the bottom rail and its bars down by 18, with a 1.2 second
transition, so the ladder opens like a fork from the left; with `From` of 1 the whole ladder opens.

Example.

```json
{ "type": "dna", "id": "gene", "at": { "x": 100, "y": 200 }, "size": { "width": 430, "height": 110 }, "sequence": "ATGGCATTCGAA", "codons": true, "label": "a gene", "colour": "violet" }
{ "type": "dna", "id": "mrna", "at": { "x": 100, "y": 360 }, "size": { "width": 430, "height": 70 }, "sequence": "AUGGCAUUCGAA", "kind": "rna", "codons": true, "label": "messenger RNA", "colour": "teal" }
```

Stages. 4, 5, 6.

## 6. unzip (step action, applies the effect Unzip)

For teaching. Pulls a DNA ladder apart from a base onwards, the replication fork and the opening of a gene before
transcription. Only `dna` reacts.

Fields.

- `component` (string, required): the id of the dna.
- `from` (int, optional, default 1): the first base that separates, counting from 1 at the left; everything from it to
  the right opens.

Validator. `from` at least 1. The registry rejects it on a component whose view does not react to `Unzip`.

Effect. `public sealed record Unzip(int From) : Effect;` in `Specs/Effects/Unzip.cs`, registered with
`services.AddEffect<Unzip>()`. The action uses `ComponentReferences` and `ComponentEffect`.

How it looks. See the dna component: the rails part with a transition. When the effect goes the ladder closes again.

Example.

```json
{ "do": "unzip", "component": "gene", "from": 4 }
```

Stages. 5, 6.

## 7. punnett (component)

For teaching. The Punnett square, which every genetics lesson fills in cell by cell. A table could hold the result but
cannot be filled in progressively nor tint by phenotype; this component starts empty and fills as cells are picked.

Fields.

- `top` (list of strings, required, 2 or 4 items, each at most 4 characters): the gametes along the top, one parent.
- `side` (list of strings, required, 2 or 4 items, each at most 4 characters): the gametes down the side, the other.
  Validator: top and side have the same length.
- `topLabel`, `sideLabel` (string, optional, at most 20): the parents, such as "Father Bb", "Mother Bb".
- `filled` (bool, optional, default false): all cells shown from the start, for a square used as a reference.

Default size 260 by 260 for 2 by 2; 4 by 4 wants 420 by 420.

Geometry. Cells count from 1 across the first row, then the second, so a 2 by 2 square is 1 2 / 3 4.

How it looks. A grid in the component's colour with the gametes in small circles along the top row and left column
(hand font, 18px). Empty cells have a dotted inner border and nothing in them. A picked (or filled) cell shows the
genotype: the two alleles joined with the capital first (b from the top and B from the side give Bb), 22px hand font,
and the cell fills with the component's palette fill colour when the genotype has at least one capital letter
(the dominant trait shows) and with the gray fill when it has none, so the 3 to 1 pattern is visible as colour before
anyone counts. Labels for the parents above the top row and left of the side column, muted. Emphasized: grid in the
accent colour.

Reacts to. `Pick` (positions index cells as above; picked cells show their genotype). With `filled` true, pick instead
brightens the picked cells and dims the rest.

Example.

```json
{ "type": "punnett", "id": "cross", "at": { "x": 500, "y": 120 }, "top": [ "B", "b" ], "side": [ "B", "b" ], "topLabel": "Father Bb", "sideLabel": "Mother Bb", "colour": "teal" }
```

Stages. 8.

## 8. population (component) with shift (step action, applies the effect ShiftTo)

For teaching. A population of individuals as a grid of dots coloured by trait, whose mix a step can change. Natural
selection is "the mix changes over generations", and this is the picture that says it without a number.

Component fields.

- `traits` (list of { `name`: string at most 16, `colour`: palette name }, required, 2 to 4): the kinds of individual.
- `counts` (list of ints, required, one per trait, each 0 or more, total 1 to 100): how many of each at the start.
- `label` (string, optional, at most 40): under the grid, such as "generation 1".
- `mixed` (bool, optional, default true): individuals of different traits interspersed (deterministic by id and
  index) rather than blocked together.

Default size 240 by 220.

How it looks. Dots of about 14 units in a 10 wide grid (rows as needed for the total), each filled with its trait's
palette colour with a 1.5px darker edge, interspersed when mixed. A legend under the grid: a small dot of each colour
with the trait's name, hand font, muted. Label under the legend. Emphasized: dot edges in the accent colour.

Reacts to. `ShiftTo` (below): the dots recolour over 1.2 seconds to the new counts, keeping the same positions, so the
learner sees individuals turn over rather than a chart redraw. Also `Strike` from the shared effects for "these were
eaten".

Step action `shift`.

- `component` (string, required): the population's id.
- `counts` (list of ints, required, one per trait, total 1 to 100): the new mix.
- Validator: counts not empty, each 0 or more, total 1 to 100. The view ignores extra or missing entries (keeps the
  old count for a missing trait) so a mismatch does not break the board; the descriptor says to give one per trait.
- Effect: `public sealed record ShiftTo(IReadOnlyList<int> Counts) : Effect;` in `Specs/Effects/ShiftTo.cs`, registered
  with `services.AddEffect<ShiftTo>()`. The action uses `ComponentReferences` and `ComponentEffect`.

Example.

```json
{ "type": "population", "id": "moths", "at": { "x": 400, "y": 120 }, "traits": [ { "name": "light", "colour": "yellow" }, { "name": "dark", "colour": "ink" } ], "counts": [ 80, 20 ], "label": "generation 1" }
{ "do": "shift", "component": "moths", "counts": [ 40, 60 ] }
```

Stages. 9. Also useful in 10 for a prey population after a predator is removed.
