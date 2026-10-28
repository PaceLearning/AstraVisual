# Biology round two: requests

The new pieces the natural selection lesson in `Findings.md` needs, most important first, then the changes it needs to
round one pieces. Names were checked against every folder under `Specs/Components` and `Specs/Actions`: `cull`,
`tone` and `trend` are free. Every component extends `EffectsView<TSpec>` and wraps its markup in `<Fx>`, so the shared
effects (pulse, shake, appear, strike, mark, glow, hide, move) come free; only the extra effects are listed.

## 1. cull (step action, applies the effect Cull)

For teaching. Natural selection is particular individuals dying before they breed. `shift` cannot show that: it
recolours dots from one mix to another, which reads as individuals changing colour, the exact misconception the lesson
fights. `cull` takes some individuals of each trait out of a population while the step plays, so the learner sees who
was eaten and that the survivors are what is left. It is the picture of "uneven survival", and also of an antibiotic
killing most of a bacterial colony or a frost killing the least hardy plants.

Fields.

- `component` (string, required): the id of the population.
- `counts` (list of ints, required, one per trait in the population's order, each 0 or more, at least one above 0):
  how many of each trait die. More than a trait has removes all of that trait.

Validator. `counts` not empty, each 0 or more, at least one above 0. The registry refuses it on a component whose view
does not react to `Cull`. The checker cannot compare the counts with the population's traits (see limitation 6); the
view ignores extra entries and treats missing ones as 0.

Effect. `public sealed record Cull(IReadOnlyList<int> Counts) : Effect;` in `Specs/Effects/Cull.cs`, registered with
`services.AddEffect<Cull>()`. The action uses `ComponentReferences` and `ComponentEffect`, like `shift`.

How it looks. The population picks which individuals of each trait die by its id hash, so the same board always culls
the same dots, scattered rather than in a block. Over about 1.5 seconds, staggered so it reads as a hunt and not a
switch, each culled dot gets a short red peck mark (a small slash in `--av-palette-red`), shrinks, and leaves an empty
dotted ring in the muted colour where it was. The survivors stay in place at full strength. The legend shows each
trait's survivors as "18 of 36". When the step ends the rings go and the dots come back. With a `shift` in the same
step, the cull applies to the shifted mix.

Reacts. `population` only (a change, below). `crowd` could react later for a colony.

Example.

```json
{ "do": "cull", "component": "moths", "counts": [ 18, 1 ] }
```

## 2. tone (step action, applies the effect ToneTo)

For teaching. Selection is always relative to an environment, and camouflage is the mechanism of this lesson: a dark
moth vanishes on sooty bark and a pale one stands out. Without a background that a step can darken, "the trees went
black" is a sentence, not a picture, and the learner has to take the birds' advantage on trust. `tone` darkens or
lightens a component's ground while the step plays. It is general: soot on bark, a beach of pale or dark sand for
mice, snow cover for hares, murky or clear water for fish.

Fields.

- `component` (string, required): the id of the component whose ground changes.
- `value` (int, required, 0 to 100): how dark the ground is, 0 the palest and 100 the darkest.

Validator. `value` from 0 to 100. The registry refuses it on a component whose view does not react to `ToneTo`.

Effect. `public sealed record ToneTo(int Value) : Effect;` in `Specs/Effects/ToneTo.cs`, registered with
`services.AddEffect<ToneTo>()`. The action uses `ComponentReferences` and `ComponentEffect`.

How it looks. The ground (see the population change below) transitions from its current tone to the new one over 1.5
seconds. The tone mixes the ground's light shade toward a near black shade (`color-mix` of the ground's palette fill and
`--av-fg` in light mode, of the ground's colour and `--av-paper` in dark mode, so dark mode still reads as dark bark
and the ink dots still show their edge). The texture strokes darken with it. When the step ends the ground goes back to
the spec's tone.

Reacts. `population` with a `ground` (a change, below).

Example.

```json
{ "do": "tone", "component": "moths", "value": 85 }
```

## 3. trend (component)

For teaching. Evolution, population growth, a predator and prey cycle, the spread of resistance: biology is full of a
quantity over time, and the teaching is the shape (an S curve, a rise and fall, a lag). `bars` shows a few values side
by side but every bar is there from the start, so the learner sees the ending before the story; and a bar chart of a
share over time does not read as a trajectory. `trend` is a line over time that a step reveals point by point, the way
`punnett` fills cell by cell, with marks for the events that turned it.

Fields.

- `labels` (list of strings, required, 2 to 12 items, each at most 8 characters): the points along the bottom, such as
  generation numbers or years.
- `values` (list of numbers, required, one per label, each from 0 to `max`).
- `max` (number, optional, above 0, default the largest value): the value at the top of the axis.
- `unit` (string, optional, at most 6 characters): written after the values, such as "%".
- `title` (string, optional, at most 40): above the chart.
- `filled` (bool, optional, default false): show every point from the start; a pick then brightens the picked points
  and dims the rest, as on `punnett`.
- `events` (list of { "at": int, a position from 1 to the number of labels; "text": string at most 24 }, optional, at
  most 3): a dashed vertical mark at that point with its text at the top, shown once the point is shown.

Validator. Same number of labels and values; values within 0 and `max`; every event's `at` within the labels; messages
written as fixes ("Give trend 'share' one value per label: it has 10 labels and 9 values.").

Default size 480 by 260.

How it looks. Hand drawn axes in the muted colour (slightly irregular lines, nudged by a fixed amount so nothing
jitters), light gridlines at a quarter, half and three quarters of `max` with their values on the left, labels along
the bottom in the hand font. Shown points are dots of about 10 units in the component's colour, joined left to right by
a 2.5px line in the same colour, with the value and unit written above the last shown point. Hidden points draw nothing
but keep their label, so the learner sees how far there is to go. An event mark is a dashed muted line from top to
bottom with its text at the top. Emphasized: the line in the accent colour.

Reacts to. `Pick` (positions index points from 1 at the left): picked points are shown. To reveal progressively, pick
[1, 2], then [1, 2, 3, 4, 5, 6], as with the Punnett square.

Example.

```json
{ "type": "trend", "id": "share", "at": { "x": 740, "y": 440 }, "size": { "width": 520, "height": 270 }, "title": "dark moths in the model wood", "labels": [ "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" ], "values": [ 10, 15, 30, 55, 80, 90, 90, 75, 55, 35 ], "max": 100, "unit": "%", "events": [ { "at": 7, "text": "clean air" } ], "colour": "violet" }
```

## Changes to existing pieces

### population: a ground with a tone

Change. Two new optional fields: `ground` (enum: none, bark, sand, grass, water; default none) and `tone` (int, 0 to
100, default 20). With a ground, the grid of dots sits on a patch of that ground filling the grid area (not the legend
or label): bark is a gray brown patch with vertical wavy fissure strokes and a few pale lichen blotches that fade as
the tone rises; sand is speckled; grass has short strokes; water has wavy lines. The view implements
`IReactsToEffect<ToneTo>` (request 2). The dots' radius also grows with the cell, up to 12 rather than the fixed 7,
when the population has a ground, so forty moths on a 400 wide patch are big enough to see against it.

Why. Camouflage is the mechanism of the lesson; without a ground the birds' choice is unexplained. Putting the ground
inside the population, rather than a separate habitat component under it, avoids a deliberate overlap that the linter
would flag and that no nesting exists to express (limitation 7).

### population: react to Cull

Change. Implement `IReactsToEffect<Cull>` as request 1 describes, and say so in the descriptor ("A step can cull it:
some individuals of each trait die and leave empty rings.").

Why. Without it the lesson has no picture of selection itself, only of its result.

### population: a carrier core per trait

Change. A new optional `inner` (palette colour) on each trait: the dot is drawn in the trait's colour with a smaller
core (about 45% of the radius) in the inner colour, and the legend shows the same. The descriptor gives the use: "for a
carrier, such as a dark Cc moth with an ink dot and a yellow core".

Why. Step 9 needs genotype shown beside phenotype: dark CC and dark Cc moths look the same to a bird but not to the
genes. Three traits with three flat colours would draw Cc as a third look, which is wrong; the core says "looks dark,
carries pale".

### population: continue from the last shown mix, and say so

Change. When a step shifts (or culls) a population and the next step shifts it again, the new tween should start from
the mix the learner last saw, not from the spec's counts. The view already tweens from its current counts when a
`ShiftTo` starts; the builder should make sure the reset when the old effect ends does not happen first (keep the last
shown counts until the next render's effects are known), and the shift descriptor should then say so instead of "go
back to the population's own counts when the step ends", which today tells the AI the opposite.

Why. Steps 6, 7 and 10 are generations in a row. Replaying each from generation 1 makes the learner watch the
population jump back and redo, which reads as the population resetting. This is the view side of limitation 1.

### punnett: a recessive colour

Change. A new optional `recessive` (palette colour, default gray): the fill for cells with no capital letter. The
component's own colour stays the grid and the dominant fill. The descriptor says: "give the recessive trait's colour,
such as yellow for pale moths, so the square matches the population beside it".

Why. Step 3 fills the cc cell, and it should be the same yellow as the pale moths; gray reads as "missing" rather than
"pale moth". Round one's cystic fibrosis square worked with gray because the recessive trait was a disease; here it is
an ordinary trait with a colour of its own.

### pick and count descriptors (shared, used by round one pieces)

Change. The `pick` descriptor still says "lines of a code box, items of a list, layers of a stack, cells of an array,
rows of a table or bars of a chart. Only those components." It should name the round one pieces that react (cell
parts, membrane channels, dna bases, punnett cells, and the trend's points once built), or better, the guide should
list them itself (limitation 4). The `count` descriptor's field text says "The id of the counter to count" while its
description names atoms and crowds too.

Why. The AI writes boards from the guide. A teacher's AI reading "Only those components" will not pick Punnett cells,
and the round one pieces go unused.
