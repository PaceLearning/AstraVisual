# Chemistry: pieces to build

Eight pieces, most important first: five components and three step actions. Together they let a board draw the
particle picture of chemistry (atoms, molecules, boxes of moving particles), the symbol picture (an equation that
counts itself) and the energy picture (a reaction profile), and let a step change each of them. Every stage in
`Findings.md` is served by these plus the pieces that exist.

Conventions these requests assume, from the brief: each component is a `Spec`, `Validator`, `Descriptor`, `View`
and scoped CSS in its own folder, wraps its markup in `Fx` so highlight, pulse, shake, bounce, appear, blink, strike,
mark and glow work for free, and registers with `Outline.None` and draws its own shape in SVG unless said
otherwise. Hand font (`--av-hand`) for labels, palette variables for colours, and everything must read in light and
dark. Frames that go over the Blazor Server circuit should stay at 20 per second or fewer; prefer CSS animation
where the motion is decorative.

Two of the components (equation and atom) are asked to remember the last value a step gave them until another step
gives a new one, so a board does not have to restate the effect on every later step. This is a workaround for
effects being per step (see `Limitations.md`); it is a small view-level choice and the descriptor should say it.

## 1. equation (component)

For. The symbol picture of a reaction. Reactants, an arrow, products, with coefficients a step can set and an
optional tally of atoms per element on each side that turns green when the two sides agree. It is the heart of
balancing (Stage 6), the ratio for stoichiometry (Stage 7), the reversible equation of equilibrium (Stage 9), weak
acid ionisation (Stage 10) and half equations in electrochemistry (Stage 11).

Fields.

- `reactants`: list of terms, 1 to 6. A term is `{ "formula": string, "coefficient": int }`; coefficient is optional,
  default 1, range 1 to 20.
- `products`: list of terms, 1 to 6, same shape.
- `reversible`: bool, default false. Draws two half arrows instead of one arrow.
- `tally`: bool, default false. Shows the per element count under each side.
- `label`: optional string, at most 40 characters, under the equation.

A formula is at most 20 characters and is made of element symbols (a capital letter with an optional lowercase
letter), digits, round brackets with a digit after them, an optional charge after a caret (`Na^+`, `SO4^2-`, `e^-`
for an electron) and an optional state in brackets at the end (`(s)`, `(l)`, `(g)`, `(aq)`). The validator rejects
anything else with a message naming the formula. Digits after a symbol or a bracket group render as subscripts, a
charge as a superscript, a state small and muted.

Look. One row in the hand font at about 30px: coefficient (bold, in the component's colour, hidden when 1), a gap,
the formula; terms joined by `+`; the arrow drawn in SVG as a hand drawn line with a head (or two stacked half arrows
for reversible) about 70 units wide. The row is centred in the box. Terms are counted left to right across
reactants then products, so a pick of position 3 on a two by two equation picks the first product. A picked term
gets a soft pill behind it in the component's `-fill` colour and its text goes to the accent colour. With `tally`
on, a second block under the row: one small line per element in the order of first appearance, showing the symbol,
the left count and the right count, in green when equal and red when not, with the symbol muted. Electrons (`e`)
and charges are not tallied. Default size 700 by 120 without the tally, 700 by 200 with it.

Effects. Reacts to Pick (terms by position), to the new Balance effect (below) and to the Fx set. While Balance is
on, the new coefficients pop in (scale from 1.4 to 1 over 300ms) and the tally recounts with the same pop on each
number that changed. The view keeps the last balanced coefficients after the step ends until another Balance
arrives, and falls back to the spec's coefficients if the board is reloaded. Emphasize colours the arrow and the
coefficients in the accent.

Example.

```json
{ "type": "equation", "id": "burn", "at": { "x": 150, "y": 70 }, "size": { "width": 1000, "height": 220 },
  "reactants": [ { "formula": "CH4" }, { "formula": "O2" } ],
  "products": [ { "formula": "CO2" }, { "formula": "H2O" } ],
  "tally": true, "colour": "ink" }
```

Stages. 6, 7, 9, 10, 11. The mockup lesson.

## 2. balance (step action, applies an effect)

For. Setting the coefficients of an equation while a step plays, so the learner watches one number change and the
tally recount. A `Balance(IReadOnlyList<int> Coefficients)` effect applied to the one component in `component`,
with `ComponentReferences` and `ComponentEffect` like count.

Fields.

- `component`: the id of an equation.
- `coefficients`: list of int, one per term counting reactants then products, 1 to 12 entries, each 1 to 20.

The validator needs at least one coefficient, each at least 1. The descriptor says the list is one number per term
in order; the view ignores extra numbers and treats missing ones as unchanged.

Look. None of its own; the equation does the drawing.

Example.

```json
{ "do": "balance", "component": "burn", "coefficients": [1, 2, 1, 2] }
```

Stages. 6, 7. The mockup lesson, steps 5 to 9.

## 3. molecule (component)

For. The particle picture of a compound: atoms as coloured circles with their symbol, bonds as sticks between them,
with lone pairs, charges, wedge and dash bonds for shape, and a skeletal mode for organic chains. It is what sits
under every formula (Stage 6), the Lewis and stick pictures of bonding (Stage 3), VSEPR shapes (Stage 4), ions and
proton transfer (Stage 10) and organic structures (Stage 12).

Fields.

- `atoms`: list of 1 to 30. An atom is `{ "element": string, "x": number, "y": number, "charge": string,
  "lonepairs": int }`. `element` is a symbol of 1 or 2 characters; `x` and `y` are 0 to 100 as percent of the box;
  `charge` is optional, at most 3 characters such as `+`, `-`, `2+`; `lonepairs` is optional, 0 to 4.
- `bonds`: list of 0 to 40. A bond is `{ "from": int, "to": int, "order": int, "style": string }`. `from` and `to`
  count atoms from 1; `order` is 1 to 3, default 1; `style` is `plain`, `wedge` or `dash`, default plain. A bond
  must join two different atoms that exist (checked in the validator against the list length).
- `skeletal`: bool, default false. Carbons are drawn as bare vertices and hydrogens on carbon are hidden, the way
  organic chemists draw chains.
- `label`: optional string, at most 40 characters, under the drawing.

Look. An SVG with viewBox 0 0 100 100 fitted inside the box (meet), the label below it in the hand font. Atoms are
circles of radius about 8 units with a 1.5 unit outline in `--av-fg` and a fill by element: H gray, C ink, N blue, O
red, F and Cl green, S yellow, P orange, Na and K violet, Mg and Ca teal, anything else the component's colour or
gray. The symbol sits in the circle in white on dark fills and `--av-fg` on light ones (gray, yellow). Bonds are
lines from circle edge to circle edge, 2 units wide; order 2 and 3 draw two or three parallel lines 3 units apart;
`wedge` is a filled triangle widening toward `to`; `dash` is a run of short parallel strokes widening toward `to`.
Lone pairs are pairs of 1.5 unit dots just outside the circle on the side with the fewest bonds. A charge is a small
superscript badge at the top right of its atom. In skeletal mode carbons have no circle and no symbol; bonds meet at
the point. Default size 240 by 200.

Effects. Reacts to Pick (atoms by position): a picked atom gets a thicker accent ring and its symbol in the accent,
and bonds between two picked atoms turn accent. Fx set for free. Emphasize gives every atom the accent ring.

Example.

```json
{ "type": "molecule", "id": "water", "at": { "x": 1000, "y": 330 }, "size": { "width": 200, "height": 190 },
  "atoms": [ { "element": "O", "x": 50, "y": 40, "lonepairs": 2 }, { "element": "H", "x": 25, "y": 70 }, { "element": "H", "x": 75, "y": 70 } ],
  "bonds": [ { "from": 1, "to": 2 }, { "from": 1, "to": 3 } ],
  "label": "water, bent", "colour": "blue" }
```

Stages. 3, 4, 6, 10, 12. The mockup lesson.

## 4. atom (component)

For. The Bohr picture of one atom: a nucleus with its proton and neutron counts and electrons on shells. A step can
pick a shell to talk about valence electrons and count the electrons to another number to make an ion while the
learner watches. Stages 1 (atoms, isotopes, ions), 2 (the same outer shell down a group), 3 (ionic transfer) and 11
(the anode losing electrons).

Fields.

- `element`: symbol, 1 or 2 characters.
- `protons`: int, 1 to 20. The first twenty elements fill 2, 8, 8, 2, which is the picture every intro course draws;
  the descriptor says so and the validator stops at 20 so the view is never wrong.
- `neutrons`: optional int, 0 to 30. Hidden from the nucleus when missing.
- `electrons`: optional int, 0 to 20, default equal to protons.
- `label`: optional string, at most 40 characters, under the drawing.

Look. SVG viewBox 0 0 100 100 fitted inside the box. The nucleus is a circle of radius 14 at the centre, filled in
the component's `-fill` colour with the outline in the component's colour, with two lines of small text in it, `11p`
and `12n` (one line when neutrons are missing). Shells are thin rings of radius 28, 40 and 48 (and 55 for a fourth)
in `--av-muted`; only the rings that hold electrons are drawn. Electrons are dots of radius 2.5 in `--av-fg` spread
evenly on their ring, filled from the inside with 2, 8, 8, 2. The symbol is written at the top left corner of the
box in the hand font; when electrons differ from protons a charge badge appears at the top right (`+`, `2+`, `-`)
in red for positive and blue for negative. Default size 220 by 220.

Effects. Reacts to Pick (shells by position, 1 nearest the nucleus): a picked ring and its dots go to the accent
colour and the ring gets thicker. Reacts to CountTo (the existing count action): electrons move to that number; a
leaving electron slides 20 units outward and fades over 600ms, an arriving one does the reverse, and the charge
badge updates when the move ends. The view keeps the counted number until another CountTo arrives. The board already
allows count on any view that reacts to CountTo, so no new action is needed; the descriptor must say "a step can
count its electrons to another number". Fx set for free with `Radius="50%"`.

Example.

```json
{ "type": "atom", "id": "sodium", "at": { "x": 120, "y": 160 },
  "element": "Na", "protons": 11, "neutrons": 12, "label": "sodium", "colour": "violet" }
```

with a later step `{ "do": "count", "component": "sodium", "value": 10 }` turning it into Na+.

Stages. 1, 2, 3, 11.

## 5. particles (component)

For. The kinetic picture: a box of particles whose arrangement and motion show the state of matter, and that a
step can heat. Stages 5 (states, phase changes, pressure), 8 (collisions and rate), 9 (a mix of two species
reaching equilibrium) and 10 (strong versus weak acids as fully or partly split), and the limiting reagent in 7.

Fields.

- `state`: `solid`, `liquid` or `gas`.
- `count`: int, 4 to 60.
- `share`: optional int, 0 to 100, the percent of particles drawn in the second colour, default 0.
- `other`: optional palette colour for that second share, default gray.
- `label`: optional string, at most 40 characters, under the box.

Look. Register with `Outline.Rectangle` so the board draws the hand drawn box, and keep the particles inside it with
a small inset. Particles are circles of about 7px filled in the component's colour (`other` for the share), with a
thin `--av-fg` outline. Solid: a grid lattice that fills the box with even spacing, each particle jiggling 1 to 2px
on a CSS keyframe with a random phase. Liquid: particles packed in the lower two thirds, each drifting on a slow
10 to 20px CSS path with its own phase, leaving a visible surface line. Gas: particles spread across the whole box
moving on straight paths and reflecting off the walls, driven by a C# timer at 20 frames per second or by long CSS
paths if that reads well enough. The label sits below the particles in the hand font. Default size 240 by 200.

Effects. Reacts to the new Heat effect (below): the level scales the jiggle amplitude and speed (0 is still, 100 is
about four times the default), and when the effect carries a state the particles rearrange to that state's layout
with an 800ms transition, so a lattice visibly breaks into a liquid and a liquid visibly spreads into a gas. A short
thermometer strip at the right edge, red at the top, fills to the level while the effect is on. Fx set for free.

Example.

```json
{ "type": "particles", "id": "ice", "at": { "x": 100, "y": 200 },
  "state": "solid", "count": 36, "label": "ice at -10 C", "colour": "blue" }
```

Stages. 5, 7, 8, 9, 10.

## 6. heat (step action, applies an effect)

For. Heating or cooling a particles box while a step plays, with an optional change of state, so the learner sees
motion rise and the arrangement break. A `Heat(int Level, ParticleState? State)` effect applied to the one
component in `component`.

Fields.

- `component`: the id of a particles box.
- `level`: int, 0 to 100. 0 is cold and still, 50 is the box's default motion, 100 is hot.
- `state`: optional `solid`, `liquid` or `gas` the particles rearrange to.

The validator keeps the level in range. The descriptor says the state is optional and that without it the
particles only move faster or slower.

Example.

```json
{ "do": "heat", "component": "ice", "level": 80, "state": "liquid" }
```

Stages. 5, 8, 9.

## 7. profile (component)

For. The energy picture of a reaction: a reaction profile with reactants and products on ledges, a hump between,
the activation energy and the energy change bracketed. A step picks the parts to name them and lowers the hump
with a catalyst. Stage 8, and the heat direction of a shift in Stage 9.

Fields.

- `reactants`: string, at most 20 characters, the left ledge label.
- `products`: string, at most 20 characters, the right ledge label.
- `delta`: int, -100 to 100, the products level relative to the reactants as a percent of the plot height; negative
  is exothermic (products lower).
- `barrier`: int, 10 to 100, the hump height above the reactants as a percent of the plot height.
- `label`: optional string, at most 40 characters, under the axes.

The validator checks the ranges and that `barrier` is greater than `delta` when delta is positive, since the hump
must be above both ledges.

Look. SVG with an L shaped axis in `--av-fg`, "Energy" written up the left axis and "Progress of reaction" under the
bottom one, both in the hand font. The reactants ledge starts at the left; the ledges are placed so both fit, with
the higher one at about 75 percent of the plot height. The curve is one smooth path (cubic segments) from the
reactants ledge up to the hump and down to the products ledge, 2.5px in the component's colour. Dashed muted guide
lines run from each ledge across the plot. A vertical double headed arrow from the reactants guide to the hump top
is labelled `Ea`; one from the reactants guide to the products guide at the right edge is labelled `ΔH` with its
sign. Ledge labels sit above their ledges. Default size 360 by 260.

Effects. Reacts to Pick with five positions: 1 the reactants ledge, 2 the hump (the transition state), 3 the
products ledge, 4 the Ea arrow, 5 the ΔH arrow; a picked part goes to the accent colour and thicker. Reacts to the
new Catalyse effect (below): a second dashed green path with its hump at the given fraction of the original barrier
draws itself (stroke dash offset over 700ms), the Ea arrow shrinks to the new hump with a transition, and a small
"with catalyst" label sits by the new hump; the ΔH arrow does not move, which is the teaching point. Fx set for free.

Example.

```json
{ "type": "profile", "id": "burning", "at": { "x": 700, "y": 120 },
  "reactants": "CH4 + 2 O2", "products": "CO2 + 2 H2O", "delta": -60, "barrier": 35, "label": "exothermic", "colour": "red" }
```

Stages. 8, 9.

## 8. catalyse (step action, applies an effect)

For. Lowering the activation energy of a profile while a step plays, to show that a catalyst gives a lower path and
leaves the energy change alone. A `Catalyse(int To)` effect applied to the one component in `component`.

Fields.

- `component`: the id of a profile.
- `to`: optional int, 10 to 90, the new barrier as a percent of the original, default 50.

Example.

```json
{ "do": "catalyse", "component": "burning", "to": 40 }
```

Stages. 8.

## What was not asked for, and why

- A shift action that moves the colour share of a particles box at step time (Stage 9). A before and after pair of
  boxes teaches the same thing today; it is the first piece to add in a second round.
- A pH strip with a moving marker (Stage 10). progress with fill does the job, in one colour.
- A periodic table component (Stage 2). A table, or cards inside a frame, is enough for a slice; a full table is too
  big for a board and the camera cannot zoom into a region of one component.
- A push action for curly arrows inside a molecule (Stage 12). It needs a step to address a part inside a component,
  which the library cannot do yet; see `Limitations.md`. A hand drawn stroke stands in.
