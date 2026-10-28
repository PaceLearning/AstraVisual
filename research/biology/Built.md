# Biology on AstraVisual boards: what was built

The pieces from `Requests.md` as they exist in the sample, registered in
`samples/AstraVisual.Sample/Specs/Subjects/BiologySpecs.cs` with their JSON information in `BiologyJson.cs`. Every
component is `Outline.None`, draws itself in SVG, inherits `EffectsView`, and so reacts to highlight, pulse, shake,
bounce, appear, blink, strike, mark, glow, hide and move for free. Only the extra effects are listed below.

Two requests changed before building:

- Request 1, `move`, was already in the sample (`Specs/Actions/Move/`, effect `MoveTo`), handled by the shared `Fx`
  wrapper with a CSS motion path, so every view that inherits `EffectsView` slides. Nothing was built for it. `hide`
  likewise exists.
- Request 3, `particles`, clashes with a chemistry piece of that name, so it is registered as `crowd` (record
  `CrowdSpec`, view `CrowdView`, folder `Specs/Components/Crowd/`). Fields and look are as requested. Write
  `"type": "crowd"` wherever `Findings.md` says `particles`.

## cell (component)

Folder `Specs/Components/Cell/`. Fields:

- `kind` (animal, plant, bacterium; required).
- `parts` (list of membrane, wall, cytoplasm, nucleus, dna, nucleolus, mitochondrion, chloroplast, ribosome, er, golgi,
  vacuole, lysosome, flagellum; required, 1 to 12, no repeats). Validator: wall and chloroplast only for plant; vacuole
  for plant (large) or animal (small); nucleus, nucleolus, er, golgi, mitochondrion, chloroplast, lysosome and vacuole
  not for bacterium; flagellum only for bacterium.
- `named` (bool, default false): every label shown all the time.
- `label` (string, at most 40).
- `phase` (interphase, prophase, metaphase, anaphase, telophase; optional): chromosomes drawn in violet in that state.
  From metaphase on the nuclear envelope is not drawn; telophase draws two small nuclei and a pinched body (a cell
  plate line for a plant).

Default size 360 by 300. Reacts to `Pick` (positions index `parts` from 1): picked parts fill in their tint with a 2.5px
stroke and show their label in the foreground colour, the rest drop to 45% opacity. Emphasized: the edge in the accent
colour. Does not move visually (it reacts to `MoveTo` through `EffectsView`, like everything, but the request asked
boards not to move it).

```json
{ "type": "cell", "id": "plant", "at": { "x": 520, "y": 80 }, "kind": "plant", "parts": [ "wall", "membrane", "nucleus", "chloroplast", "mitochondrion", "vacuole", "ribosome" ], "label": "a leaf cell", "colour": "green" }
```

Differences from the request. Labels are placed outward from the centre with a leader line and clamped inside the box,
so a long name near an edge (endoplasmic reticulum) is pulled in rather than cut off; at the default size two labels
can still touch when many parts are named at once. `nucleolus` is also refused for a bacterium (the request listed
nucleus but not nucleolus; a bacterium has neither).

## crowd (component, requested as particles)

Folder `Specs/Components/Crowd/`. Fields:

- `count` (int, required, 1 to 40).
- `shape` (dot, ion, molecule; default dot).
- `charge` (string, at most 3): inside an ion.
- `label` (string, at most 24).
- `still` (bool, default false): idle drift off.

Default size 160 by 100; a count of 1 sits centred in its box. Positions come from a Halton sequence shifted by a hash
of the id, so the same board always looks the same and no two crowds look alike. Reacts to `CountTo` (the `count`
action): a `Tween` moves the shown count over 1.2 seconds, the ones above it shrink and fade out, new ones pop in.
Reacts to `MoveTo` (the `move` action) through `Fx`; both at once is fine. Emphasized: edges in the accent colour.

```json
{ "type": "crowd", "id": "o2out", "at": { "x": 240, "y": 100 }, "size": { "width": 240, "height": 110 }, "count": 12, "label": "oxygen", "colour": "red" }
{ "type": "crowd", "id": "naone", "at": { "x": 730, "y": 415 }, "size": { "width": 50, "height": 50 }, "count": 1, "shape": "ion", "charge": "+", "colour": "violet" }
```

Differences from the request. Only the name. A `count` above 40 draws 40.

## membrane (component)

Folder `Specs/Components/Membrane/`. Fields:

- `direction` (vertical, horizontal; default vertical).
- `channels` (list of `{ "kind": channel | pump | carrier, "label": string at most 24 }`, at most 4).
- `label` (string, at most 40): above a vertical membrane, left of a horizontal one.

Default size 80 by 400 (give 400 by 80 for horizontal). Channel i of n is centred at the start plus i / (n + 1) of the
length with a 40 unit gap, as promised, so a `move` straight across goes through it. Channel teal, pump violet with an
ATP tag at the inner end, carrier blue. Reacts to `Pick` (positions index `channels` from 1): picked slabs fill in and
the gap fills with the accent soft colour, the rest drop to 50%. Emphasized: heads outlined in the accent colour.

```json
{ "type": "membrane", "id": "membrane", "at": { "x": 600, "y": 80 }, "size": { "width": 80, "height": 540 }, "colour": "yellow", "channels": [ { "kind": "channel", "label": "glucose channel" }, { "kind": "pump", "label": "sodium pump" } ] }
```

Differences from the request. None of substance; a channel's `label` is optional.

## dna (component)

Folder `Specs/Components/Dna/`. Fields:

- `sequence` (string, required, 1 to 24, letters A C G T, or A C G U for rna; validated per kind).
- `kind` (dna, rna; default dna).
- `show` (both, top; default both; refused for rna).
- `codons` (bool, default false).
- `label` (string, at most 40).

Default size 420 by 110, 34 units per base plus a 10 unit gap between codon groups; size the box to 34 times the length
plus 20. Rails in the component's colour with 5' and 3' at the ends; bars coloured A green, T red, U red, C blue,
G orange. Reacts to `Pick` (positions index bases from 1 at the left): picked bars fill in, grow 3 units and bold their
letter, the rest drop to 50%. Reacts to `Unzip`: every base from `from` onwards slides its top half up 18 units and its
bottom half down 18 over 1.2 seconds, with a slanted rail piece joining the closed and open parts; it closes again when
the step ends. Emphasized: rails in the accent colour.

```json
{ "type": "dna", "id": "gene", "at": { "x": 100, "y": 200 }, "size": { "width": 430, "height": 110 }, "sequence": "ATGGCATTCGAA", "codons": true, "label": "a gene", "colour": "violet" }
{ "type": "dna", "id": "mrna", "at": { "x": 100, "y": 360 }, "size": { "width": 430, "height": 70 }, "sequence": "AUGGCAUUCGAA", "kind": "rna", "codons": true, "label": "messenger RNA", "colour": "teal" }
```

Differences from the request. None.

## unzip (step action, applies Unzip)

Folder `Specs/Actions/Unzip/`, effect `Specs/Effects/Unzip.cs` (`Unzip(int From)`). Fields `component` (required) and
`from` (int, default 1, at least 1). Only `dna` reacts; the registry refuses it elsewhere.

```json
{ "do": "unzip", "component": "gene", "from": 4 }
```

## punnett (component)

Folder `Specs/Components/Punnett/`. Fields:

- `top`, `side` (lists of strings, required, 2 or 4 items each, the same number on both, each at most 4 characters).
- `topLabel`, `sideLabel` (string, at most 20).
- `filled` (bool, default false).

Default size 260 by 260 (420 by 420 for 4 by 4). Cells count from 1 across the first row, then the second. A shown
cell gives the genotype with the capital first (b from the top and B from the side give Bb; gametes of several
letters pair letter by letter, so BR and bR give BbRR), tinted in the component's fill when it has a capital and gray
when not. Reacts to `Pick`: picked cells show their genotype; with `filled` true, picked cells stay bright and the
rest dim to 40%. Emphasized: grid in the accent colour.

```json
{ "type": "punnett", "id": "cross", "at": { "x": 500, "y": 120 }, "top": [ "B", "b" ], "side": [ "B", "b" ], "topLabel": "Father Bb", "sideLabel": "Mother Bb", "colour": "teal" }
```

Differences from the request. The side label is written rotated along the left edge to leave room for the cells.

## population (component) with shift (step action, applies ShiftTo)

Folder `Specs/Components/Population/`. Fields:

- `traits` (list of `{ "name": string at most 16, "colour": palette name }`, required, 2 to 4).
- `counts` (list of ints, required, one per trait, each 0 or more, total 1 to 100).
- `label` (string, at most 40).
- `mixed` (bool, default true).

Default size 240 by 220. Dots in a grid ten wide, each trait's colour with a darker edge, interspersed by a hash of the
id and the place when mixed, blocked together when not. Legend and label under the grid. Reacts to `ShiftTo`: a
`Tween` moves each count from the current mix to the new one over 1.2 seconds and each dot keeps its place, so the
learner sees scattered individuals turn over; a count missing from the shift keeps its old value; the mix returns to
the spec's counts when the step ends. Emphasized: dot edges in the accent colour. `strike` works through `Fx`.

Action `shift`: folder `Specs/Actions/Shift/`, effect `Specs/Effects/ShiftTo.cs` (`ShiftTo(IReadOnlyList<int> Counts)`).
Fields `component` (required) and `counts` (required, not empty, each 0 or more, total 1 to 100). Only `population`
reacts.

```json
{ "type": "population", "id": "moths", "at": { "x": 400, "y": 120 }, "traits": [ { "name": "light", "colour": "yellow" }, { "name": "dark", "colour": "ink" } ], "counts": [ 80, 20 ], "label": "generation 1" }
{ "do": "shift", "component": "moths", "counts": [ 40, 60 ] }
```

Differences from the request. None.

## Writing the membrane lesson

The storyboard in `Findings.md` works as written once `particles` is replaced by `crowd`. `count` on a crowd is the
existing `count` action; `move` is the existing `move` action; `pick membrane [1]` opens the glucose channel.
