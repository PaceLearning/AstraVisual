# Chemistry round two: pieces to build

Four new pieces for the bonding lesson in `Findings.md`, most important first: two step actions and two components.
Then the small changes the lesson needs in round one pieces. The names are free: none is a folder under
`Specs/Components` or `Specs/Actions` today.

The conventions are the brief's: a folder per piece, `Fx` around every view so the shared effects work, the hand font
for words, palette variables for colours, right in light and dark, SVG text through `Specs/Shared/SvgText.cs` with
`::deep` rules, and motion in CSS where it is decorative.

## 1. transfer (step action, applies effects)

For. Ionic bonding in one action: electrons leave one atom and arrive on another, in that order, and only then do
the charge badges change. Today the same picture needs two count actions that run at the same moment, so the learner
sees sodium lose an electron and chlorine gain one at once, with nothing joining them; the order is the lesson (it
leaves, it crosses, it lands, now they are ions). Also for magnesium oxide (two electrons) and, with two actions, for
one atom giving to two (calcium chloride), and for the anode losing electrons in electrochemistry.

Fields.

- `from`: the id of the atom that gives.
- `to`: the id of the atom that takes. Must differ from `from`.
- `electrons`: int, 1 to 3, how many move; 1 when left out.
- `side`: optional `right`, `left`, `above` or `below`, the side of the giving atom the taking atom is on; `right`
  when left out. It only sets the direction the electrons leave in and arrive from.

Effects. Applies two new effects: `Give(int Electrons, Side Side)` to `from` and `Take(int Electrons, Side Side)` to
`to`, through `ComponentReferences` on both fields (so the checker requires both ids to exist and to react). The
validator checks the range and that the ids differ, with messages written as fixes.

Look, carried out by the atom view (see "Changes to existing pieces"). From 0 to 700 ms the giving atom's outer
electrons, as many as `electrons`, slide outward toward `side` by about a third of the atom's width and fade. From 700
to 1300 ms the taking atom's new electrons slide in from the opposite side onto its outer ring (or a new ring) and the
other electrons on that ring make room. At 1300 ms both charge badges pop in. Arrived electrons are drawn with the
other mark from the taking atom's own (a cross among dots, a dot among crosses), so the dot and cross convention shows
where they came from. Both atoms keep the result after the step, the way they keep a count, until a count or another
transfer arrives. When two Give effects reach one atom in one step (two transfer actions from calcium), it gives the
sum.

Example.

```json
{ "do": "transfer", "from": "sodium", "to": "chlorine", "electrons": 1, "side": "right" }
```

Why `side` and not the other atom's place: an action builds its effects from its own fields and cannot see where the
other atom is (see `Limitations.md`), so the electron cannot fly the whole way across the gap. Leaving toward the
other atom and arriving from this one reads as one trip.

## 2. dotcross (component)

For. The covalent bonding picture every course draws: each atom's outer shell as a circle, bonded atoms with their
circles overlapping, shared pairs sitting in the overlap, one electron of each pair a dot and one a cross so the
learner sees each atom brought one. The molecule piece draws sticks and lone pairs but cannot show that a bond is a
pair of electrons, one from each atom, nor that the shared pair counts in both shells. This is that picture, and the
pick badge makes the "count inside each circle" check a single step.

Fields.

- `atoms`: list of 1 to 8. Each `{ "element": "C", "x": 50, "y": 50, "outer": 4, "cross": true }`: `element` a symbol
  of 1 or 2 characters, `x` and `y` 0 to 100 as a percent of the box (the centre of the circle), `outer` 0 to 8 the
  atom's own outer electrons, `cross` optional bool (false: its electrons are dots).
- `bonds`: list of 0 to 12. Each `{ "from": 1, "to": 2, "order": 1 }`: atoms counted from 1, different, `order`
  optional 1 to 3, 1 when left out.
- `label`: optional, at most 40 characters, under the drawing.

The validator checks the ranges, that each bond joins two different atoms that exist, and that no atom's bond orders
add up to more than its `outer` (each bond takes one of its own electrons per order). The descriptor says to place
bonded atoms about 28 apart so their circles overlap, and that hydrogen has outer 1.

Look. Registered with `Outline.None`; an SVG with a 100 by 100 viewBox fitted with meet, the label under it. Each atom
is a circle of radius 16 with a 1.5 unit outline in `--av-fg` and its symbol in the middle in the hand font. For each
bond, `order` pairs sit in the lens where the two circles overlap, stacked across the bond, each pair one mark from
each atom. The atom's other outer electrons are drawn on its circle in pairs, on the side away from its bonds, as for
the molecule's lone pairs. Dots are 1.6 unit discs in `--av-fg`; crosses are small x marks in the component's colour.
Default size 260 by 220.

Effects. Reacts to Pick (atoms by position): the picked atom's circle goes accent and thicker, every electron inside
it (its own and both marks of every shared pair it is in) goes accent, and a small badge beside the circle shows how
many electrons that is (8 for carbon in methane, 2 for each hydrogen). Reacts to the new Join effect (action 4): when
the step starts the atoms jump apart, each pushed out from the drawing's centre until no circles touch, with every
electron unpaired on its own circle; over the join's time they slide back to their places and the shared electrons
glide into the lenses. When the step ends it rests joined, which is its normal look. Fx for the rest.

Example.

```json
{ "type": "dotcross", "id": "sharing", "at": { "x": 720, "y": 140 }, "size": { "width": 300, "height": 200 },
  "atoms": [ { "element": "C", "x": 50, "y": 50, "outer": 4, "cross": true },
             { "element": "H", "x": 50, "y": 16, "outer": 1 }, { "element": "H", "x": 84, "y": 50, "outer": 1 },
             { "element": "H", "x": 50, "y": 84, "outer": 1 }, { "element": "H", "x": 16, "y": 50, "outer": 1 } ],
  "bonds": [ { "from": 1, "to": 2 }, { "from": 1, "to": 3 }, { "from": 1, "to": 4 }, { "from": 1, "to": 5 } ],
  "label": "methane, dot and cross", "colour": "gray" }
```

A double bond, oxygen: two O atoms with outer 6 at (36, 50) and (64, 50) and one bond of order 2, four electrons in
the lens and two lone pairs on each.

## 3. lattice (component)

For. The giant ionic structure: a grid of alternating positive and negative ions, so the learner sees that there is no
pair inside salt, that each ion is pulled from every side, and that heating only shakes it until it is very hot. The
particles box with a 50 percent share scatters its two colours at random and has no charges or sizes, which teaches
the opposite of a lattice.

Fields.

- `cation`: string, at most 8 characters, the positive ion in formula notation, such as `Na^+` or `Mg^2+`.
- `anion`: string, at most 8 characters, the negative ion, such as `Cl^-` or `O^2-`.
- `rows`: int, 2 to 8.
- `columns`: int, 2 to 10.
- `other`: optional palette colour for the anions; green when left out. Cations use the component's colour.
- `label`: optional, at most 40 characters, under the grid.

Only one to one lattices are drawn (NaCl, MgO, LiF); the descriptor says so. The validator checks the ranges and that
each ion has a charge after a caret with the right sign.

Look. Registered with `Outline.None`. Ions alternate like a chessboard, starting with a cation at the top left. Anions
are drawn about 1.5 times the radius of cations, both sized so neighbours just touch and the grid fills the box above
the label. Each ion is a circle filled in its `-fill` colour with a thin outline in its colour and its sign (`+`,
`2+`, `-`, `2-`) in the middle. Default size 300 by 200.

Effects. Reacts to Pick (ions by position, row by row from the top left): the picked ion gets a thicker accent ring and
a short accent arrow from each of its neighbours (up to four) points at it, the pulls that hold it. Reacts to Heat (the
round one effect): the level scales a jiggle in place, 0 still, 50 about 1 to 2 px, 100 about 6 px; with state liquid
the ions leave their places and drift in the lower two thirds under a surface line, still roughly alternating; with
state gas they fly as the particles box's gas does. A thermometer strip at the right edge as on the particles box. Fx
for the rest.

Example.

```json
{ "type": "lattice", "id": "crystal", "at": { "x": 40, "y": 560 }, "size": { "width": 280, "height": 170 },
  "cation": "Na^+", "anion": "Cl^-", "rows": 4, "columns": 6, "label": "salt, a giant lattice",
  "colour": "violet", "other": "green" }
```

## 4. join (step action, applies an effect)

For. Showing sharing as something that happens: the atoms of a dot and cross diagram start apart with their own
electrons and come together while the step plays, so the pairs form in the overlap before the learner's eyes.
Without it the bonded diagram simply is there, and "sharing" is only a word.

Fields.

- `component`: the id of a dotcross.
- `seconds`: optional number, 0.5 to 5, how long the coming together takes; 1.2 when left out.

Effects. Applies `Join(double Seconds)` to the one component through `ComponentReferences` and `ComponentEffect`. The
look is the dotcross's (request 2). It lasts the step; afterwards the diagram rests joined, so nothing needs restating.

Example.

```json
{ "do": "join", "component": "sharing", "seconds": 1.5 }
```

## Changes to existing pieces

### atom: a `cross` field, and reacting to Give and Take

Change. Add `cross` (optional bool, false when left out): the atom's electrons are drawn as small x marks in its
colour instead of dots. Make the view react to the new `Give` and `Take` effects from transfer, as described in
request 1, keeping the result after the step like a count. Electrons that arrived by Take keep the other mark until a
count resets the atom. The descriptor says a step can transfer electrons to or from it.

Why. Dot and cross is how ionic bonding is drawn in every course; without the cross the learner cannot tell sodium's
electron from chlorine's own after the transfer, which is the point of step 3.

### particles: a `shape` field and a `forces` field

Change. Add `shape` (optional `dot` or `molecule`, dot when left out): molecule draws each particle as a small cluster
of touching circles, as the crowd's molecule look does. Add `forces` (optional bool, false when left out): in the
solid and liquid layouts, faint dashed ticks join each particle to its nearest neighbours; under Heat they fade as the
level rises and vanish when the particles rearrange to a gas.

Why. Step 11 must show that boiling methane leaves every molecule whole; dots cannot say "molecule", and the faint ticks
are the weak pulls between molecules that the heat breaks in step 10. Both serve every later lesson on intermolecular
forces (water against methane, why iodine sublimes).

### heat: say it also heats a lattice

Change. The heat descriptor says "Only a box of particles", and the component field's text says the id of a box of
particles. Reword both to "a box of particles or a lattice". The checker already allows any view that reacts to Heat,
so only the words change.

Why. Step 10 heats the lattice and the particles box together; an AI reading only the heat entry would not try it.

### count: say it also counts an atom's electrons

Change. The round one gap B still stands: the shared `count` descriptor says it is only for a counter. Reword it to "a
counter, a crowd, or the electrons of an atom".

Why. Step 2 counts both atoms back to neutral so Previous shows the right picture, and the AI should find that from
the action's own entry.

## What was not asked for, and why

- A brittleness action (a lattice layer sliding by one so like charges meet and it cracks). It is a good next step in
  the same lesson, but the lesson already has twelve steps; the lattice could take it later as a `shear` effect.
- Giant covalent structures (diamond, graphite) and metallic bonding. They are the next lesson, and the lattice with a
  single kind of particle would cover a 2D picture of diamond; a sea of electrons is a new component of its own.
- A shift action on the particles box for equilibrium. Still the natural next piece after round one, but not this
  lesson's.
