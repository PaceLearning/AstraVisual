# Biology round two: what was built

The pieces from `Requests.md` as they exist in the sample, registered in
`samples/AstraVisual.Sample/Specs/Subjects/BiologySpecs.cs` with their JSON information in `BiologyJson.cs`. The
storyboard in `Findings.md` was written out as a board (all eight components, steps 1, 4, 5 and 6) and passes the board
check with no lint warnings; each view was also rendered once with the lesson's effects to make sure it draws.

## cull (step action, applies Cull)

Folder `Specs/Actions/Cull/`, effect `Specs/Effects/Cull.cs` (`Cull(IReadOnlyList<int> Counts)`), registered with
`AddEffect<Cull>()`, `ComponentReferences` and `ComponentEffect` like `shift`. Fields:

- `component` (string, required): the id of the population.
- `counts` (list of ints, required): how many of each trait die, one per trait in the population's order.

Validator: `counts` not empty, each 0 or more, at least one above 0, with messages written as fixes ("Give the cull on
'moths' at least one count above 0, or leave the cull out."). The registry refuses it on anything but a population
("A punnett can't react to Cull. Components that can: population.").

How it looks. For each trait, the population ranks that trait's places by a hash of its id and takes the first
`counts[i]`, so the same board always culls the same scattered dots. The culled dots are then ordered by a second hash
and staggered evenly over 1.1 seconds; each gets a red peck slash, swells, shrinks away in 0.45 seconds and leaves a
dotted ring in the muted colour, so the whole hunt takes about 1.5 seconds. Survivors stay put. The legend shows each
trait's survivors as "18 of 36". When the step ends the rings go and the dots come back. With a `shift` in the same
step the cull applies to the mix the shift ends on. A cull on a later step plays again from the start.

```json
{ "do": "cull", "component": "moths", "counts": [ 18, 1 ] }
```

Differences from the request. One addition: when the step after a cull shifts the population, the culled places pop
back in as newborns (a small scale in), so "the gaps fill with new moths" in step 6 is a picture. The legend shows the
final survivors from the start of the step rather than counting down with each peck.

## tone (step action, applies ToneTo)

Folder `Specs/Actions/Tone/`, effect `Specs/Effects/ToneTo.cs` (`ToneTo(int Value)`), registered with
`AddEffect<ToneTo>()`. Fields:

- `component` (string, required): the id of the population whose ground changes.
- `value` (int, required, 0 to 100): 0 the palest, 100 the darkest.

Validator: `value` from 0 to 100 ("Give the tone on 'moths' a value from 0 (palest) to 100 (darkest); it has 101.").
The registry refuses it on anything but a population.

How it looks. The population's ground fill is `color-mix` of a near black and the ground's pale shade at the tone's
percentage, and CSS transitions it over 1.5 seconds; the texture strokes are mixed from the current ground toward the
near black, so they darken with it, and bark's lichen fades out (opacity 0.85 at tone 0, gone by about 70). In light
mode the near black is `--av-fg` mixed with the ground's strong shade and the pale end is the ground's palette fill; in
dark mode the near black is `--av-paper` mixed with the strong shade and the pale end is the strong shade mixed with
the paper. When the step ends the ground goes back to the spec's tone, with the same transition.

```json
{ "do": "tone", "component": "moths", "value": 85 }
```

Differences from the request. None in the action. On a population without a ground the board accepts it and nothing
changes (the registry knows the view reacts, not whether it has a ground); the descriptor says so.

## trend (component)

Folder `Specs/Components/Trend/` (`TrendSpec`, `TrendEvent`, validator, descriptor, `TrendView`). `Outline.None`, so it
draws its own axes. Fields:

- `labels` (list of strings, required, 2 to 12, each at most 8 characters).
- `values` (list of numbers, required, one per label, each from 0 to `max`).
- `max` (number, optional, above 0; default the largest value).
- `unit` (string, optional, at most 6).
- `title` (string, optional, at most 40).
- `filled` (bool, default false).
- `events` (list of `{ "at": int, "text": string }`, optional, at most 3; `at` from 1 to the number of labels, text 1 to
  24 characters). The field text spells out the item shape, since the guide prints the record by its C# name.

Validator messages are written as fixes and name the trend, for example "Give trend 'share' one value per label: it has
10 labels and 9 values." and "Put the event "x" on trend 'share' at a point from 1 to 10: it is at 12.".

Default size 480 by 260. Look: the title centred at the top in the muted colour; axes in the muted colour as slightly
bent quadratic paths with fixed nudges (nothing jitters); light gridlines at a quarter, half and three quarters of `max`
with their values and unit on the left, plus the max value at the top; labels along the bottom in the hand font, always
shown. Shown points are 10 unit dots in the component's colour joined by 2.5px segments, with the value and unit above
the last shown point. Reacts to `Pick` (positions from 1 at the left): picked points show; with `filled` every point
shows and a pick dims the rest to 30%. Newly shown points draw in from the left one after another (0.18 seconds apart,
each segment drawing itself toward its point), while points already shown on the step before stay still, so `pick
[1, 2]` then `pick [1, 2, 3, 4, 5, 6]` reads as the line growing. An event mark is a dashed muted upright line with its
text at the top beside it, flipped to the left of the mark near the right edge, shown once its point is shown.
Emphasized: the line and dots in the accent colour, the title too.

```json
{ "type": "trend", "id": "share", "at": { "x": 740, "y": 440 }, "size": { "width": 520, "height": 270 }, "title": "dark moths in the model wood", "labels": [ "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" ], "values": [ 10, 15, 30, 55, 80, 90, 90, 75, 55, 35 ], "max": 100, "unit": "%", "events": [ { "at": 7, "text": "clean air" } ], "colour": "violet" }
```

Differences from the request. The max value is also written at the top of the axis. Values above `max` are refused
only when `max` is given (without it the max is the largest value). With nothing picked and `filled` false the chart
shows axes and labels only, like an unpicked Punnett square.

## Changes to population

Folder `Specs/Components/Population/`.

- Ground and tone. New `ground` (`PopulationGround`: none, bark, sand, grass, water; lowercase names; default none,
  left out of written JSON) and `tone` (int 0 to 100, default 20, validated). With a ground, the grid area (not the
  legend or label) is a patch with slightly wobbly edges: bark is a gray brown mix of the gray and orange palettes with
  upright wavy fissures and pale lichen blotches that fade as the tone rises, sand is speckled, grass has short
  slanted blades, water has wavy lines. Textures come from a seeded random by the id, so the same board always looks
  the same, and are rebuilt only when the size changes. With a ground the rows spread to fill the patch, every dot is
  nudged a little by its hash so the moths look scattered rather than gridded, and the radius grows with the cell up to
  12 (12 for forty moths on 400 by 290). Reacts to `ToneTo`.
- Ink on a ground. On a ground, an ink trait (and an ink core) is drawn in `--pop-ink`: `--av-ink` in light mode, and in
  dark mode a near black made from `--av-paper`, because the palette's ink is near white in dark mode and a white
  "dark moth" on dark bark would undo the camouflage.
- Cull. Implements `IReactsToEffect<Cull>` as described under `cull`; the descriptor says "A step can cull it: some
  individuals of each trait die and leave empty rings, and the legend reads the survivors."
- Carrier core. `PopulationTrait` has a new optional `inner` (palette colour): the dot is drawn in the trait's colour
  with a core of 45% of the radius in the inner colour, and the legend swatch shows the same with a radial gradient.
  The traits field text gives the use: "such as a dark Cc moth with an ink dot and a yellow core".
- Last shown mix. The view already started a shift's tween from the counts on show, because the core calls `OnEffect`
  before `OnParametersSet` when the step changes; the reset now lives in `OnParametersSet` with a comment saying why it
  must stay there, and it only happens on a step without a shift. So steps 6, 7, 8 run [36, 4] to [34, 6], then
  [34, 6] to [4, 36], then hold. The `shift` descriptor now says: "It starts from the mix shown on the step before, so
  on consecutive steps a shift continues from the last generation and a restated shift holds still; rings left by a
  cull on the step before fill with newborns. A step without a shift shows the population's own counts again, so
  restate the last shift on every later step that should keep the mix."
- The descriptor gives the size for forty on a ground (400 by 290), the grounds, the tone, the cull, and no longer
  suggests `strike` for "these were eaten" (cull is the picture of that now; strike still crosses out the whole thing).

```json
{ "type": "population", "id": "moths", "at": { "x": 40, "y": 90 }, "size": { "width": 400, "height": 290 }, "traits": [ { "name": "pale", "colour": "yellow" }, { "name": "dark", "colour": "ink" } ], "counts": [ 36, 4 ], "label": "one wood, 40 moths", "ground": "bark", "tone": 15 }
{ "type": "population", "id": "genes", "at": { "x": 40, "y": 470 }, "size": { "width": 400, "height": 240 }, "traits": [ { "name": "dark CC", "colour": "ink" }, { "name": "dark Cc", "colour": "ink", "inner": "yellow" }, { "name": "pale cc", "colour": "yellow" } ], "counts": [ 19, 17, 4 ], "label": "the same 40, by genes" }
```

## Changes to punnett

Folder `Specs/Components/Punnett/`. New optional `recessive` (palette colour, default gray): cells with no capital
letter fill with that colour's palette fill (`--av-palette-<recessive>-fill`), as the dominant cells fill with the
square's own colour's fill. The square's colour stays the grid and the dominant fill. The descriptor says "Give the
recessive trait's colour, such as yellow for pale moths, so the square matches the population beside it."

```json
{ "type": "punnett", "id": "cross", "at": { "x": 740, "y": 100 }, "size": { "width": 280, "height": 280 }, "top": [ "C", "c" ], "side": [ "C", "c" ], "topLabel": "dark moth Cc", "sideLabel": "dark moth Cc", "colour": "ink", "recessive": "yellow" }
```

Difference from the request. The cc cell uses the yellow fill shade (pale yellow) while the population's pale moths
are dots in the strong yellow shade, so they match in hue, not exactly in shade; that follows the square's own rule
that cells are tinted with fills.

## Not changed here

`pick` and `count` descriptors were already updated by someone else, but the `pick` description does not yet name the
trend's points among the parts it picks; `Specs/Actions/Pick/` is outside this builder's folders, so the trend's own
descriptor says that a step can pick its points.
