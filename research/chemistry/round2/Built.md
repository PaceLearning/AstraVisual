# Chemistry round two: what was built

All four new pieces from `Requests.md` are in the sample app and registered in `Specs/Subjects/ChemistrySpecs.cs`, with
one `[JsonSerializable]` each in `Specs/Subjects/ChemistryJson.cs`. Components live in `Specs/Components/Dotcross/` and
`Specs/Components/Lattice/`, actions in `Specs/Actions/Transfer/` and `Specs/Actions/Join/`, and the three new effects
in `Specs/Effects/Give.cs`, `Take.cs` and `Join.cs`. Every view wraps its markup in `Fx`, so highlight, pulse, shake,
bounce, appear, blink, strike, mark, glow, hide and move work on all of them; the Fx set is not repeated below.

The storyboard board in `Findings.md` (all eleven components and the steps that use the new pieces) was run through
the real `BoardChecker` with every registration and checks clean, and each new view was rendered through Blazor's
`HtmlRenderer` with its effects on, including the transfer's three moments (0 s, 0.9 s, 1.6 s).

## 1. transfer (step action)

JSON name `transfer`. Fields: `from` (the giving atom's id), `to` (the taking atom's id, different), `electrons`
(optional int, 1 to 3, default 1), `side` (optional `right`, `left`, `above` or `below`, default `right`).

Effects. Applies `Give(int Electrons, TransferSide Side)` to `from` and `Take(int Electrons, TransferSide Side)` to
`to`, so the checker requires both ids to exist and both views to react; only the atom does. The validator checks the
range and that the ids differ, with messages written as fixes ("A transfer's to needs to be a different atom from its
from.").

Look, carried out by the atom view. 0 to 700 ms: the giving atom's outer ring turns so the leaving electrons face
`side`, and they slide 33 units (a third of the drawing) that way and fade. At 700 ms the emptied ring goes and the
taking atom draws its new electrons, which slide in from the opposite side over 600 ms onto its outer ring; that ring
turns so the arrivals sit facing where they came from and the others glide round to make room. At 1300 ms both badges
pop in (the badge is keyed on its text, so a change from + to 2+ pops too). Arrived electrons wear the other mark.

```json
{ "do": "transfer", "from": "sodium", "to": "chlorine", "electrons": 1, "side": "right" }
```

Differences from the request.

- The effects carry a sample enum `TransferSide` rather than the core's `Side`, because `Side` has no JSON converter
  and a property level converter on a nullable enum is not reliable with the source generator. The JSON is the same.
- The shared `ComponentReferences` and `ComponentEffect` take one field each and `AddStepAction` takes one of each, so
  the transfer has its own two small classes, `TransferReferences` and `TransferEffects`, in its folder. They use the
  same core calls (`IdIn`, `Applies`) twice.
- Playing a transfer step again does not transfer twice. The atom remembers what it had before each step that
  transferred and starts from that when the step plays again, so Next, Previous, Next on step 3 still shows Na+ and
  Cl- rather than Na2+.
- If the step ends before 1300 ms, the atom settles at once on the result.
- A cross that arrives on an atom of dots is drawn in ink, not in the giving atom's colour: the take cannot know the
  other atom's colour (an action builds its effects from its own fields).

## 2. dotcross (component)

JSON name `dotcross`. Fields: `atoms` (1 to 8, each `{ "element": "C", "x": 50, "y": 50, "outer": 4, "cross": true }`,
element a 1 or 2 character symbol, x and y 0 to 100, outer 0 to 8, cross optional), `bonds` (optional, at most 12, each
`{ "from": 1, "to": 2, "order": 1 }`, order optional 1 to 3), `label` (optional, at most 40 characters). The validator
checks the ranges, that each bond joins two different atoms that exist, and that no atom's bond orders add up to more
than its outer, naming the atom ("Atom 1 (H) has outer 1 but its bonds share 2 of its electrons; raise its outer or
lower its bond orders, ...").

Effects. Reacts to Pick (atoms by position: circle accent and thicker, every electron inside it accent, both marks of
every shared pair it is in included, and an accent badge beside the circle with the count: 8 for carbon in methane, 2
for each hydrogen) and to the new Join. Emphasize turns every circle accent. Registered with `Outline.None`; default
size 260 by 220; 100 by 100 viewBox fitted with meet, label under it.

Look. Each atom a circle with a 1.5 unit outline in `--av-fg`, its symbol in the middle in the hand font. Each bond's
pairs sit in the lens at the midpoint, one mark from each atom side by side along the bond, the pairs stacked across
it. The atom's unshared electrons sit on its circle in pairs (a single one when odd), each pair in the free direction
furthest from its bonds and earlier pairs, as the molecule's lone pairs do. Dots are 1.6 unit discs in ink; crosses are
small x marks in the component's colour (ink when it has none). The badge goes just outside the circle in the freest
direction that stays in the drawing and off the other circles, or inside the circle beside the symbol when there is no
such place. Join: the atoms are pushed out from the centroid until every two circles are at least 8 units apart, the
shared electrons wait on their own atom's circle facing the partner, and after a 0.3 s pause everything slides back
over the join's seconds. The drawing is keyed on a join counter, so the animation runs again each time a join starts.

```json
{ "type": "dotcross", "id": "sharing", "at": { "x": 720, "y": 140 }, "size": { "width": 300, "height": 200 },
  "atoms": [ { "element": "C", "x": 50, "y": 50, "outer": 4, "cross": true },
             { "element": "H", "x": 50, "y": 22, "outer": 1 }, { "element": "H", "x": 78, "y": 50, "outer": 1 },
             { "element": "H", "x": 50, "y": 78, "outer": 1 }, { "element": "H", "x": 22, "y": 50, "outer": 1 } ],
  "bonds": [ { "from": 1, "to": 2 }, { "from": 1, "to": 3 }, { "from": 1, "to": 4 }, { "from": 1, "to": 5 } ],
  "label": "methane, dot and cross", "colour": "gray" }
```

Differences from the request.

- The circle radius is 16 as asked, but grows (up to 22) so the longest bond's circles still overlap by 4 units. The
  request's own example and the storyboard place the hydrogens 34 from carbon, where circles of 16 would not touch
  and the pairs would float in a gap; there the radius is 19. The descriptor still says to place bonded atoms about 28
  apart, and its example uses 28.
- The badge is accent filled with the number in paper colour, so it reads against the circles.
- Join waits 0.3 s before moving, so the learner sees the atoms apart before they come together.

## 3. lattice (component)

JSON name `lattice`. Fields: `cation` (at most 8 characters, a positive charge after a caret: `Na^+`, `Mg^2+`),
`anion` (at most 8, a negative charge after a caret: `Cl^-`, `O^2-`), `rows` (2 to 8), `columns` (2 to 10), `other`
(optional palette colour for the anions, default green), `label` (optional, at most 40 characters). The validator
checks the ranges and the charge signs ("The cation 'Na^-' needs a positive charge after a caret, such as Na^+ or
Mg^2+.").

Effects. Reacts to Pick (ions by position, row by row from the top left: a 3 px accent ring and the sign in accent, and
an accent arrow from beside each neighbour's sign across the contact into the picked ion, up to four) and to Heat
(level and state, as below). Registered with `Outline.None`; default size 300 by 200; cations take the component's
colour, violet when it has none.

Look. Ions alternate like a chessboard from a cation at the top left; anions are 1.5 times the cation radius and the
pitch is 2.5 cation radii, so neighbours just touch and the grid fills the field (the box less a 10 unit inset, a 14
unit strip at the right for the thermometer, and 24 for the label), centred along the slack side. Each ion is a circle
in its `-fill` colour with a 1.5 px outline in its colour and its sign (`+`, `2+`, `−`, `2−`) in the hand font. Heat:
the level sets a jiggle of 6 × (level/100)² px (1.5 at 50, 6 at 100), each ion on its own phase; at rest and at level 0
the lattice is still. With state `liquid` the ions slide over 800 ms into a jittered grid in the lower two thirds under
a dashed surface line, cations on the even cells and anions on the odd ones so they still roughly alternate, shrunk to
fit (about 0.9) and drifting 4 to 8 px. With state `gas` they shrink to 0.75 and fly bouncing paths worked out in C# and
run as CSS motion paths, as the particles box does. The thermometer strip shows while a heat is on. The `aria-label`
names both ions.

```json
{ "type": "lattice", "id": "crystal", "at": { "x": 40, "y": 560 }, "size": { "width": 280, "height": 170 },
  "cation": "Na^+", "anion": "Cl^-", "rows": 4, "columns": 6, "label": "salt, a giant lattice",
  "colour": "violet", "other": "green" }
```

Differences from the request. The pull arrows show only while the ions are in their lattice places (not during a
liquid or gas heat). In the liquid the ions are drawn slightly smaller, since a lattice's worth of touching ions does
not fit in two thirds of the height. Emphasize turns only the label accent, so a highlight on the same step as a pick
does not drown the picked ion.

## 4. join (step action)

JSON name `join`. Fields: `component` (a dotcross id), `seconds` (optional number, 0.5 to 5, default 1.2). Applies
`Join(double Seconds)` through `ComponentReferences` and `ComponentEffect`; the validator keeps the seconds in range.
The look is the dotcross's (above).

```json
{ "do": "join", "component": "sharing", "seconds": 1.5 }
```

As requested, apart from the 0.3 s pause before the atoms move.

## Changes to existing pieces

### atom

- New field `cross` (bool, default false): electrons are drawn as small x marks in the atom's colour.
- Reacts to Give and Take as described under transfer, keeping the result after the step like a count. Electrons that
  arrived by Take wear the other mark (a cross among dots, a dot among crosses, in ink) and their ring turns so they sit
  toward where they came from, until a count clears them.
- Electrons are now placed with a CSS `translate` on an SVG group rather than `cx` and `cy`, so a cross can glide round
  its ring the same way a dot does. The count's slide and fade are unchanged.
- The descriptor gains the `cross` field and says a step can transfer electrons to or from it; the example now sets
  `cross: true` on sodium.

### particles

- New field `shape` (`dot` or `molecule`, default dot): molecule draws each particle as three touching circles in an
  18 by 18 cluster, the crowd's molecule look, filled with the box's colour (or the second colour for the share).
- New field `forces` (bool, default false): in solid and liquid layouts, faint dashed ticks in `--av-muted` join each
  particle to its nearest neighbours (up to four within 1.3 times the nearest distance), drawn across the gap between
  their edges. Under Heat they fade as 1 minus level/100 and are not drawn in a gas; after a change of state they fade
  in again once the particles have settled.
- The descriptor describes both fields.

### heat

The descriptor and the component field now say "a box of particles or a lattice", and say what the level does to a
lattice. The spec's doc comments say the same. The registration is unchanged.

### count

Already done before this round, as the brief said; not touched.

## The storyboard

Every step in `Findings.md` can be written with these pieces and the existing ones. The board as laid out (with the
new fields `cross`, `shape`, `forces` and the new types `dotcross` and `lattice`) and its steps using `count`, `pick`
on the atoms, the lattice and the dotcross, `transfer`, `move`, `balance`, `join`, `heat` on the lattice and the
particles box, `glow` and `mark` passes the board checker with no problems.
