# Chemistry: what was built

All eight pieces from `Requests.md` are in the sample app, registered in `Specs/Subjects/ChemistrySpecs.cs` with
their JSON in `Specs/Subjects/ChemistryJson.cs`. Components live in `Specs/Components/<Name>/`, actions in
`Specs/Actions/<Name>/`, and the three new effects in `Specs/Effects/Balance.cs`, `Heat.cs` and `Catalyse.cs`.
Every component wraps its markup in `Fx`, so highlight, pulse, shake, bounce, appear, blink, strike, mark, glow,
hide and move work on all of them; the Fx set is not repeated below.

A note that applies to the three SVG pieces (molecule, atom, profile): Razor reserves the `<text>` tag, so SVG text
is written through `Specs/Components/Molecule/SvgText.cs`, a helper that emits the element as markup. Markup carries
no scoped CSS attribute, so those views style their texts with `::deep` rules. Nothing changes for the board author.

## 1. equation (component)

JSON name `equation`. Fields: `reactants` (list of 1 to 6 terms), `products` (list of 1 to 6 terms), `reversible`
(bool, default false), `tally` (bool, default false), `label` (optional, at most 40 characters). A term is
`{ "formula": "O2", "coefficient": 2 }` with the coefficient optional, 1 to 20, 1 when left out. A formula is at most
20 characters: element symbols with counts, bracket groups with a count after them, an optional charge after a caret
(`Na^+`, `SO4^2-`, `e^-` for an electron) and an optional state at the end (`(s)`, `(l)`, `(g)`, `(aq)`). The
validator names the offending formula.

Reacts to Pick (terms by position, reactants then products from 1: a soft pill in the `-fill` colour and accent text),
to Balance (new coefficients pop in from 1.4 scale over 300 ms, and every tally number that changed pops too) and to
Emphasize (arrow and coefficients in the accent). Counts show as subscripts, a charge as a superscript, a state small
and muted. Electrons and charges are not tallied. The tally lists elements in order of first appearance, green when
the two sides agree and red when not.

The view keeps the last balanced coefficients after the step ends until another Balance arrives; a board reload
falls back to the spec's coefficients.

```json
{ "type": "equation", "id": "burn", "at": { "x": 150, "y": 70 }, "size": { "width": 1000, "height": 220 },
  "reactants": [ { "formula": "CH4" }, { "formula": "O2" } ],
  "products": [ { "formula": "CO2" }, { "formula": "H2O" } ],
  "tally": true, "colour": "ink" }
```

Differences from the request. The default size is one value, 700 by 120; the descriptor tells the AI to give 200 of
height with the tally. A coefficient above 1 also pops once when the board first draws, since the pop plays on
creation. The arrow is drawn at 70 by 30 and the row wraps onto a second line if the box is too narrow rather than
clipping.

## 2. balance (step action)

JSON name `balance`. Fields: `component` (an equation id), `coefficients` (list of int, 1 to 12 entries, each 1 to
20). Applies the `Balance(IReadOnlyList<int> Coefficients)` effect to the one component, through
`ComponentReferences` and `ComponentEffect`. The equation ignores extra numbers and leaves terms with no number as
they are.

```json
{ "do": "balance", "component": "burn", "coefficients": [1, 2, 1, 2] }
```

As requested.

## 3. molecule (component)

JSON name `molecule`. Fields: `atoms` (list of 1 to 30), `bonds` (optional list of at most 40), `skeletal` (bool,
default false), `label` (optional, at most 40 characters). An atom is `{ "element": "O", "x": 50, "y": 40,
"charge": "-", "lonepairs": 2 }` with `element` a capital letter and an optional lowercase one, `x` and `y` 0 to 100
as a percent of the box, `charge` optional (at most 3 characters) and `lonepairs` optional (0 to 4). A bond is
`{ "from": 1, "to": 2, "order": 2, "style": "wedge" }` with `from` and `to` counting atoms from 1 and different (checked
against the atom count), `order` optional 1 to 3, `style` optional `plain`, `wedge` or `dash`.

Reacts to Pick (atoms by position: a thicker accent ring and the symbol in the accent; a bond between two picked
atoms goes accent) and to Emphasize (every atom gets the accent ring). Default size 240 by 200; the drawing is a
100 by 100 viewBox fitted with meet, the label under it. Fills by element: H gray, C ink, N blue, O red, F and Cl
green, S yellow, P orange, Na and K violet, Mg and Ca teal, anything else the component's colour or gray. Bonds run
from circle edge to circle edge, 2 units wide, with parallel sticks 3 units apart for order 2 and 3, a filled wedge
or a run of widening dashes toward `to`. Lone pairs are pairs of 1.5 unit dots on the side furthest from the bonds.
In skeletal mode carbons are bare vertices and hydrogens on carbon are hidden with their bonds.

```json
{ "type": "molecule", "id": "water", "at": { "x": 1000, "y": 330 }, "size": { "width": 200, "height": 190 },
  "atoms": [ { "element": "O", "x": 50, "y": 40, "lonepairs": 2 }, { "element": "H", "x": 25, "y": 70 }, { "element": "H", "x": 75, "y": 70 } ],
  "bonds": [ { "from": 1, "to": 2 }, { "from": 1, "to": 3 } ],
  "label": "water, bent", "colour": "blue" }
```

Differences from the request. Symbols on dark fills are in the paper colour rather than white so they read in dark
mode, where the palette fills are lighter. A charge's `-` is drawn as a proper minus sign. The free side for lone
pairs is chosen among twelve directions, 30 degrees apart.

## 4. atom (component)

JSON name `atom`. Fields: `element` (a symbol), `protons` (int, 1 to 20), `neutrons` (optional int, 0 to 30),
`electrons` (optional int, 0 to 20, default equal to protons), `label` (optional, at most 40 characters).

Reacts to Pick (shells by position, 1 nearest the nucleus: the ring goes accent and thicker, its dots accent) and to
CountTo from the existing `count` action: electrons move to that number, a leaving electron slides 20 units outward
and fades over 600 ms, an arriving one does the reverse, and the charge badge updates when the move ends. The view
keeps the counted number until another CountTo arrives. Fx with `Radius="50%"`. Registered with `Outline.None`;
default size 220 by 220. Nucleus radius 14 in the `-fill` colour with the outline in the component's colour, `11 p`
and `12 n` inside (one line without neutrons); rings at 28, 40, 48 and 55 in `--av-muted`, only those that hold
electrons; electrons as 2.5 unit dots filled 2, 8, 8, 2; the symbol at the top left; a badge at the top right in red
for positive and blue for negative when electrons differ from protons.

```json
{ "type": "atom", "id": "sodium", "at": { "x": 120, "y": 160 },
  "element": "Na", "protons": 11, "neutrons": 12, "label": "sodium", "colour": "violet" }
```

with a later step `{ "do": "count", "component": "sodium", "value": 10 }` turning it into Na+.

Differences from the request. The count's value is rounded and clamped to 0 to 20. The electrons on a ring are spread
evenly among those present, so when one leaves the others slide round over 0.4 s after the leaving one has faded.
The `count` action's own descriptor (in the shared registration, not editable in this round) still says "Only a
counter"; the atom's descriptor says a step can count its electrons, and the board checker allows it because the view
reacts to CountTo.

## 5. particles (component)

JSON name `particles`. Fields: `state` (`solid`, `liquid` or `gas`), `count` (int, 4 to 60), `share` (optional int,
0 to 100), `other` (optional palette colour, default gray), `label` (optional, at most 40 characters). Registered
with `Outline.Rectangle`, so the board sketches the box; default size 240 by 200.

Reacts to Heat: the level scales the motion (0 still, 50 the box's own motion, 100 about four times as lively) and a
thermometer strip at the right edge, red at the top, fills to the level; when the effect carries a state the
particles slide to that state's layout over 800 ms, so a lattice breaks into a liquid and a liquid spreads into a
gas. Solid is an even lattice over the box, each particle jiggling 1 to 2 px with its own phase. Liquid is packed in
the lower two thirds from the bottom up, each drifting 10 to 20 px on its own slow path, under a dashed surface line.
Gas is spread over the whole box, each particle flying straight and reflecting off the walls.

```json
{ "type": "particles", "id": "ice", "at": { "x": 100, "y": 200 },
  "state": "solid", "count": 36, "label": "ice at -10 C", "colour": "blue" }
```

Differences from the request. The gas does not use a C# timer: each particle's bouncing path (eight wall reflections,
then a straight run back to its start so the loop closes) is worked out once in C# from a hash of the component id
and the particle index, and the browser runs it as a CSS motion path, so no frames cross the circuit at all.
Particles do not collide with each other. The share is an exact rounded count of particles chosen in a fixed scattered
order. Level 0 pauses the animations rather than shrinking them to nothing.

## 6. heat (step action)

JSON name `heat`. Fields: `component` (a particles id), `level` (int, 0 to 100), `state` (optional `solid`, `liquid`
or `gas`). Applies `Heat(int Level, ParticleState? State)` to the one component. The validator keeps the level in
range; the descriptor says the state is optional and that without it the particles only move faster or slower.

```json
{ "do": "heat", "component": "ice", "level": 80, "state": "liquid" }
```

As requested.

## 7. profile (component)

JSON name `profile`. Fields: `reactants` (string, at most 20 characters), `products` (string, at most 20 characters),
`delta` (int, -100 to 100, products relative to reactants as a percent of the plot height, negative exothermic),
`barrier` (int, 10 to 100, the hump above the reactants), `label` (optional, at most 40 characters). The validator
checks the ranges and that `barrier` is above `delta` when `delta` is positive.

Reacts to Pick with five positions (1 the reactants ledge, 2 the hump, 3 the products ledge, 4 the Ea arrow, 5 the
energy change arrow; a picked part goes accent and thicker), to Catalyse (a dashed green path with its hump at the
given fraction of the barrier reveals itself from the left over 700 ms, the Ea arrow shrinks to the new hump with a
transition, a small "with catalyst" label sits by it, and the energy change arrow does not move) and to Emphasize
(the curve in the accent). Registered with `Outline.None`; default size 360 by 260. The drawing is an SVG in board
units: an L shaped axis, "Energy" up the left, "Progress of reaction" under the bottom, dashed muted guides from each
ledge, one smooth cubic hump in the component's colour, the Ea arrow from the reactants guide up to the hump and the
energy change arrow between the guides at the right.

```json
{ "type": "profile", "id": "burning", "at": { "x": 700, "y": 120 },
  "reactants": "CH4 + 2 O2", "products": "CO2 + 2 H2O", "delta": -60, "barrier": 35, "label": "exothermic", "colour": "red" }
```

Differences from the request. The levels are percents of the plot height at scale 1 whenever the whole picture fits
in 78 percent of it, and squeezed to fit when `barrier` minus a negative `delta` is bigger, so the higher ledge sits
at about 75 percent only in the usual cases. The energy change arrow is labelled with its sign (`ΔH < 0`, `ΔH > 0` or
`ΔH = 0`) rather than a number. The catalysed path reveals itself through an SVG clip that widens, not a stroke
dash offset, because a dashed stroke cannot also draw itself with a dash offset. The catalysed path runs from ledge
to ledge like the original.

## 8. catalyse (step action)

JSON name `catalyse`. Fields: `component` (a profile id), `to` (optional int, 10 to 90, the new barrier as a percent
of the original, default 50). Applies `Catalyse(int To)` to the one component.

```json
{ "do": "catalyse", "component": "burning", "to": 40 }
```

As requested.

## The storyboard

Every step of the mockup lesson in `Findings.md` can be written with these pieces and the existing ones: `equation`
with `tally` for `burn`, four `molecule` components, `balance` on `burn` in steps 5 to 9, `pick` on the equation
(terms) and on the molecules (atoms), and the existing `highlight`, `banner`, `popup`, `caption`, `mark`, `glow`,
`appear`, `pulse` and `point`. The equation keeps its balanced coefficients across steps, so restating the balance in
steps 6 to 9 is harmless but no longer needed unless the board is reloaded on that step.
