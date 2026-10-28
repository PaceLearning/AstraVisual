# Chemistry on AstraVisual boards: findings

How chemistry is taught from zero to hero on hand drawn boards, what each stage must show, which pieces already
serve it and which new pieces it needs. The new pieces are specified in `Requests.md`; what the library cannot do is
in `Limitations.md`.

## How a chemistry board teaches

Chemistry is taught by moving between three pictures of the same thing: the particles (atoms, molecules, ions drawn
as circles and sticks), the symbols (formulas and equations) and the measurements (mass, energy, concentration, pH).
Nearly every misconception comes from a learner holding only one of the three. A good board therefore puts two or
three of these side by side and lets the steps walk the eye between them: pick an atom in the drawing, pick the
same atom in the formula, count it in the tally.

The step by step reveal matters more in chemistry than in most subjects because the rules are rules of counting and
conservation. A step that shows a count change (electrons leaving, a coefficient doubling, a hump lowering) teaches
the rule; a finished picture only states it.

The pieces that exist today cover the words around the picture well (card, note, callout, text, popup, caption,
banner, point, number, table, list, counter with count, progress with fill, arrows). What they cannot draw is the
particle picture itself: an atom with its shells, a molecule from atoms and bonds, a box of moving particles, an
equation that counts its own atoms, an energy curve. Those five drawings, and three step actions that change them
(balance, heat, catalyse), are what the subject needs and what `Requests.md` asks for.

## The zero to hero path

### Stage 1. Atoms and their parts

Concept. Matter is made of atoms; an atom is a nucleus of protons and neutrons with electrons in shells around it.
Atomic number, mass number, isotopes, ions as atoms that gained or lost electrons.

Picture. The Bohr diagram: a nucleus circle with the counts written in it (11 p, 12 n), rings for shells, electrons
as dots on the rings filled 2, 8, 8. Beside it the symbol block as on the periodic table. For isotopes two atoms side
by side with the same shells and a different neutron count. For ions the same atom before and after, an electron
leaving and a charge badge appearing.

Step by step. Reveal the nucleus first (what gives the element its identity), then the first shell and its two
electrons, then the next shells. A step that picks the outer shell introduces valence electrons. A step that counts
the electrons down from 11 to 10 turns sodium into Na+ while the learner watches.

Existing pieces. card and text for the symbol block, counter with count for atomic number and mass, table for a
few elements, popup and point for the words, highlight and glow on whatever is talked about.

New pieces. atom (component). It reacts to pick (shells counting from the nucleus) and count (electrons to a value,
animated), so ions need no extra action.

### Stage 2. The periodic table and its patterns

Concept. Elements ordered by atomic number fall into periods (rows) and groups (columns); a group shares the number
of outer electrons and so shares behaviour. Metals left, non metals right, noble gases full. Trends across a period
and down a group (atomic radius, reactivity).

Picture. A compact slice of the table (the first 20 elements, or one group and one period), not the full 118. Atoms
of a group stacked so the learner sees the same outer shell count repeating. A trend as an arrow across the slice.

Step by step. Show the slice, pick a row and say "one more electron each step", pick a column and show three atom
diagrams with the same outer count. Then an arrow across for a trend.

Existing pieces. table for the slice (pick picks rows, so periods can be picked but groups cannot), card per element
as a cell when a small region is drawn by hand with cards, arrow for a trend, frame around a group, atom from Stage
1 for the repeating outer shell.

New pieces. None requested. Group picking on a table is a limitation (table picks rows only), noted in
`Limitations.md`; drawing a group as a column of cards inside a frame works today.

### Stage 3. Bonding: ionic transfer and covalent sharing

Concept. Atoms bond to reach a full outer shell. Metals give electrons to non metals (ionic: ions and a lattice);
non metals share pairs (covalent: molecules). Lewis dot pictures. Metallic bonding as a sea of electrons.

Picture. Ionic: Na and Cl Bohr diagrams side by side, the outer electron of Na moving to Cl, then both with charge
badges and full shells. Covalent: two atoms with their outer dots, two dots pulled into the overlap, then the line
that stands for the shared pair. The learner must see that the dot picture and the stick picture are the same thing.

Step by step. Two atoms, pick both outer shells, count one down and the other up in the same step (two count
actions), then highlight the charges. For covalent: molecule with lone pairs shown, then the same molecule as
sticks.

Existing pieces. arrow between the two atoms for the transfer, text for charges, popup for the rule of eight,
callout for exceptions.

New pieces. atom (count for the transfer, pick for outer shells), molecule (component) drawn from atoms and bonds
with optional lone pairs and charges, for the Lewis and the stick pictures.

### Stage 4. Molecules and 3D shape

Concept. Electron pairs repel, so a molecule has a shape (VSEPR): linear, bent, trigonal planar, pyramidal,
tetrahedral. Lone pairs take room and bend the shape. Shape plus bond polarity gives molecular polarity.

Picture. The molecule drawn with wedge bonds (coming out) and dashed bonds (going in), lone pairs as dot pairs
sitting where they push, bond angles written beside. Water and ammonia next to methane so the learner sees the lone
pairs eat the angle. A small arrow for a dipole.

Step by step. Methane as a flat drawing, then the same with wedge and dash, then pick the lone pair of ammonia and
show the angle shrink from 109.5 to 107, then water at 104.5.

Existing pieces. text for angles, arrow for dipoles, card for the shape name, table of shapes.

New pieces. molecule with bond styles plain, wedge and dash and with lone pairs. True 3D is out of reach (see
`Limitations.md`); wedge and dash is how every textbook does it on paper and it is enough.

### Stage 5. States of matter and particle motion

Concept. Solid, liquid and gas are the same particles with different motion and spacing. Heating adds kinetic
energy; a phase change is where the arrangement breaks. Pressure and temperature of a gas come from collisions.

Picture. Three boxes of particles: a tidy lattice jiggling in place, a crowded liquid sliding around, a sparse gas
flying and bouncing off the walls. The same box heated in steps so the lattice loosens and the particles spread.

Step by step. One box as a solid, heat it a little (faster jiggle, still a lattice), heat it past melting (lattice
breaks), heat it past boiling (particles fill the box and hit the walls). Then two boxes side by side, one with more
particles, to say pressure.

Existing pieces. counter with count for temperature, progress with fill for a thermometer, card for the state name,
arrow for heat in and out, bars for a heating curve sketch.

New pieces. particles (component) with a state and a count, and heat (step action) that sets a level and optionally
a new state the particles rearrange to.

### Stage 6. Chemical reactions and balancing equations

Concept. A reaction rearranges atoms into new molecules; atoms are never made or lost. A chemical equation is a
sentence of formulas; coefficients multiply whole molecules and subscripts never change. Balancing is counting each
element on both sides until they match.

Picture. The equation across the top with a tally of atoms per element under each side, the molecules drawn under
their formulas so the learner sees that CH4 is one carbon and four hydrogens. Mismatched tally rows in red, matched
in green, coefficients popping in one at a time.

Step by step. Count the left, count the right, see what does not match, add one coefficient, recount, repeat. The
counting after every change is the whole lesson. This is the lesson chosen for the mockup below.

Existing pieces. molecule (from Stage 3) under each term, note for the rule, callout for what a coefficient means,
mark check when balanced, glow green.

New pieces. equation (component) with reactants, products and an optional tally; balance (step action) that sets
coefficients and recounts the tally with animation. equation reacts to pick (terms counting left to right) so a step
can point at CH4 and O2 while talking.

### Stage 7. Moles and stoichiometry

Concept. The mole counts particles in amounts you can weigh. Molar mass links grams to moles; the coefficients of a
balanced equation are mole ratios. Limiting reagent and percentage yield.

Picture. A ladder across the board: grams of A, moles of A, moles of B, grams of B, with the conversion factor
written on each arrow. The ratio read off the equation above. A limiting reagent as two piles of particles where
one runs out.

Step by step. Start at the known mass, count a counter to moles, highlight the ratio on the equation, count the
next counter, finish at the answer. Each step highlights one arrow and runs one count.

Existing pieces. equation (Stage 6) with pick for the ratio, counter with count for each rung, arrow with labels
for the conversions, table for molar masses, bars for before and after amounts, particles with two colours for the
limiting reagent picture.

New pieces. None beyond the equation and particles already requested. A second colour share on the particles box is
part of the particles request so a mixture can be drawn.

### Stage 8. Energy in reactions: profiles, activation energy, catalysts, rates

Concept. Bonds break (costs energy) and form (releases energy); the net is exothermic or endothermic. Reactions
need an activation energy to start. A catalyst gives a lower path. Rate rises with temperature, concentration and
surface area because collisions are more frequent and more energetic.

Picture. The reaction profile: energy up, progress across, reactants on a ledge, a hump, products on a lower or
higher ledge, Ea bracketed on the hump, delta H bracketed between ledges. A catalyst drawn as a second, lower hump
in a different colour. For rates, two particle boxes at different heat levels with collision words.

Step by step. Draw the ledges, then the hump and name Ea, then the delta H bracket and say exothermic, then lower
the hump with a catalyst and point out that delta H did not change. For rates, heat a particle box and say "more
collisions, harder collisions".

Existing pieces. particles and heat (Stage 5) for collisions, counter for temperature, callout for the catalyst rule,
arrow for "energy out".

New pieces. profile (component) that draws the curve from a barrier height and a delta, reacts to pick (reactants,
transition state, products, Ea bracket, delta H bracket) and to catalyse; catalyse (step action) that lowers the
barrier to a fraction of itself.

### Stage 9. Equilibrium and Le Chatelier

Concept. Reversible reactions reach a state where forward and reverse rates are equal and amounts stop changing.
The position of equilibrium shifts when concentration, pressure or temperature change, in the direction that
undoes the change.

Picture. A reversible equation with two half arrows. A particle box with two colours where the mix stops changing.
Two bars or counters for the amounts settling. For a shift: a before and after pair of boxes with one colour share
larger.

Step by step. Start with all reactants (one colour), run the step and the box becomes a mix, say "forward slows,
reverse speeds up, they meet". Then add reactant and show the share move right. Then heat and show the share move
toward the endothermic side.

Existing pieces. equation with reversible arrows, particles with a second colour share for the mix, counter with
count for amounts, bars for a sketch, heat for the temperature change, table for the Le Chatelier rules.

New pieces. None requested beyond the reversible field on equation. A shift action that changes the colour share of
a particles box at step time would be the natural next piece; today a before and after pair of boxes does it.

### Stage 10. Acids and bases

Concept. Acids give protons, bases take them (Bronsted). Strong versus weak as fully versus partly ionised. The pH
scale as a log scale of H+ concentration. Neutralisation and titration.

Picture. A proton hopping from HCl to water to make H3O+ and Cl-. A pH scale drawn as a coloured strip from red
through green to blue with the common things marked on it. Strong versus weak as two particle boxes, one all split
into ions, one mostly whole. A titration curve as a sketch.

Step by step. Show the molecule before and after the proton move, then the two boxes for strong and weak, then the
scale and place lemon juice, water, bleach along it.

Existing pieces. molecule with charges for the ions, equation with reversible arrows for a weak acid, particles with
two colours for strong versus weak ionisation, progress with fill for a pH slider (0 to 100 standing for 0 to 14,
one colour), table for the scale with pick, bars for the titration curve sketch.

New pieces. None requested. A coloured pH strip with a moving marker would be a nicer piece than progress; it is a
nice to have, not a need, and is listed in `Limitations.md` under the fixed palette.

### Stage 11. Electrochemistry

Concept. Oxidation is losing electrons, reduction is gaining them; a redox reaction can be split into half
reactions. A galvanic cell separates them so the electrons go through a wire. The electrochemical series predicts
which way they flow.

Picture. Two beakers (circles or cards) with electrodes, a wire over the top through a bulb, a salt bridge between,
half equations under each beaker, electrons shown going from anode to cathode along the wire, ions moving in the
bridge.

Step by step. Draw the two half cells, write the two half equations, pick the one that gives electrons, show the
wire and the direction, then the salt bridge and why it is needed.

Existing pieces. card and circle for beakers and electrodes, arrow with a label for the wire and the electron
direction, equation for half reactions (charges in formulas are supported), icon bolt for the bulb, atom with count
for the electron loss at the anode, table for the series with pick.

New pieces. None requested. The thing this stage really wants, electrons flowing along the wire while the step
plays, is a line animation the canvas does not have; it is listed near the top of `Limitations.md`.

### Stage 12. Organic structures and mechanisms

Concept. Carbon chains and rings, functional groups, naming, isomers. Drawing conventions from full structural to
skeletal. Mechanisms as curly arrows that show electron pairs moving.

Picture. A molecule drawn as sticks, with the functional group ringed; the same molecule as a skeletal zigzag. For a
mechanism, two or three molecule drawings in a row with a curly arrow from a lone pair or a bond to where it goes.

Step by step. Draw the chain, pick the functional group, show the skeletal form, then the mechanism one curly arrow
per step with the product forming on the right.

Existing pieces. molecule from Stage 3 (carbon chains are just atoms and bonds; a skeletal form is the same molecule
with the carbons unlabelled, which the request covers with a skeletal field), frame around a functional group, arrow
between molecules for the reaction step, stroke for a hand drawn curly arrow.

New pieces. None beyond molecule. Curly arrows inside a molecule that appear on a chosen step are a limitation
(nothing inside a component can be pointed at or revealed by a step except by pick), noted in `Limitations.md` with a
suggested push action for a later round.

## Summary of what each stage needs

| Stage | New component | New step action | Existing pieces that carry it |
| --- | --- | --- | --- |
| 1 Atoms | atom | (count, pick on atom) | card, counter, table, popup |
| 2 Periodic table | | | table, card, frame, arrow, atom |
| 3 Bonding | atom, molecule | | arrow, text, callout |
| 4 Shape | molecule | | text, arrow, table |
| 5 States | particles | heat | counter, progress, card, arrow |
| 6 Reactions | equation, molecule | balance | note, callout, mark, glow |
| 7 Stoichiometry | | | equation, counter, arrow, table, particles |
| 8 Energy | profile | catalyse | particles, heat, callout |
| 9 Equilibrium | | | equation, particles, counter, heat |
| 10 Acids and bases | | | molecule, equation, particles, progress, table |
| 11 Electrochemistry | | | card, circle, arrow, equation, atom, icon |
| 12 Organic | | | molecule, frame, arrow, stroke |

## The lesson for the mockup page: balancing the burning of methane

One concept: a chemical equation is balanced by changing coefficients, never subscripts, until every element
counts the same on both sides. Nine steps. It uses the equation, balance and molecule pieces from `Requests.md`
plus existing pieces only.

Canvas: 1300 by 700.

### Components on the board

| id | type | at (x, y) | size (w, h) | fields |
| --- | --- | --- | --- | --- |
| burn | equation | 150, 70 | 1000, 220 | reactants [{formula "CH4"}, {formula "O2"}], products [{formula "CO2"}, {formula "H2O"}], tally true, colour ink |
| methane | molecule | 150, 330 | 200, 190 | atoms C at centre, four H around it; four single bonds; colour gray |
| oxygen | molecule | 420, 330 | 200, 190 | two O atoms, one double bond; colour red |
| dioxide | molecule | 720, 330 | 200, 190 | O, C, O in a line, two double bonds; colour red |
| water | molecule | 1000, 330 | 200, 190 | O with two H bent at about 105 degrees, two single bonds; colour blue |
| rule | note | 150, 560 | 320, 110 | text "Change the big number in front (the coefficient). Never the small number (the subscript)."; colour yellow |
| meaning | callout | 520, 560 | 380, 110 | kind info, text "2 O2 is two oxygen molecules, four oxygen atoms. 2 H2O is two water molecules." |
| ratio | card | 960, 560 | 280, 110 | label "1 : 2 : 1 : 2", detail "molecules, and so moles"; colour teal |

All coefficients start at 1 (hidden, since 1 is never written). The equation's tally shows C, H and O for each
side; before balancing it reads C 1 and 1, H 4 and 2, O 2 and 3, with the H and O rows in red.

Molecule atom coordinates (percent of the box). methane: C (50, 50), H (50, 15), H (85, 50), H (50, 85), H (15, 50),
bonds 1-2, 1-3, 1-4, 1-5 order 1. oxygen: O (30, 50), O (70, 50), bond 1-2 order 2. dioxide: O (20, 50), C (50, 50),
O (80, 50), bonds 2-1 and 2-3 order 2. water: O (50, 40), H (25, 70), H (75, 70), bonds 1-2 and 1-3 order 1.

### Steps

1. Title "Methane burns". Camera: burn, methane, oxygen, dioxide, water. Actions: highlight [burn]; banner at burn
   "Atoms are never made or lost. They are rearranged." Teaching point: the equation is a sentence; the molecules
   below are what the words mean. The tally is visible and two rows are red, which is the question of the lesson.

2. Title "Read a formula". Camera: methane, burn. Actions: pick methane [1] (the carbon); pick burn [1] (the CH4
   term); popup at methane "CH4 is one carbon and four hydrogens. The small 4 is a subscript. It describes the
   molecule and must not change." Teaching point: subscripts are part of the molecule's identity.

3. Title "Count both sides". Camera: burn. Actions: highlight [burn]; caption at burn "Left: C 1, H 4, O 2. Right: C 1,
   H 2, O 3. Hydrogen and oxygen do not match." Teaching point: counting is the method; the red rows in the tally say
   where the work is.

4. Title "Carbon is already fine". Camera: burn, methane, dioxide. Actions: pick burn [1, 3]; pick methane [1]; pick
   dioxide [2]; popup at burn "One carbon on each side. Leave it." Teaching point: only fix what is wrong, and
   start with the element that appears in the fewest places.

5. Title "Fix hydrogen with a coefficient". Camera: burn, water. Actions: balance burn coefficients [1, 1, 1, 2]; pick
   burn [1, 4]; popup at water "Four H on the left, so two H2O on the right. The 2 in front multiplies the whole
   molecule: two O and four H." Teaching point: a coefficient multiplies everything in the formula. The H row turns
   green and the O row now reads 2 and 4.

6. Title "Oxygen moved, count again". Camera: burn, oxygen. Actions: pick burn [2, 3, 4]; caption at burn "Right side
   O: 2 in CO2 plus 2 in 2 H2O is 4. Left has 2. Put 2 in front of O2."; balance burn coefficients [1, 2, 1, 2].
   Teaching point: fixing one element moves another, so recount every time. All three rows go green.

7. Title "Balanced". Camera: burn, methane, oxygen, dioxide, water. Actions: balance burn coefficients [1, 2, 1, 2];
   mark [burn] kind check; glow [burn] colour green; popup at burn "C 1 and 1. H 4 and 4. O 4 and 4. Every atom on
   the left is on the right." Teaching point: the finished state and the check that proves it.

8. Title "What the 2 means". Camera: oxygen, water, meaning, rule. Actions: balance burn coefficients [1, 2, 1, 2];
   appear [meaning]; pulse [oxygen, water]; point at rule "Coefficients, never subscripts." Teaching point: 2 O2 is
   two molecules of O2; writing O4 would be a different (and wrong) substance.

9. Title "The same numbers are the recipe". Camera: burn, ratio. Actions: balance burn coefficients [1, 2, 1, 2];
   appear [ratio]; pick burn [1, 2, 3, 4]; caption at ratio "One methane needs two oxygens and gives one carbon
   dioxide and two waters. Scale it up and it is moles." Teaching point: the bridge to stoichiometry; coefficients are
   a ratio of molecules and of moles.

### Notes for the agent writing the board JSON

- Every action in the storyboard is either an existing action (highlight, banner, popup, caption, pick, mark, glow,
  appear, pulse, point) or balance from `Requests.md`. pick on burn, methane, oxygen, dioxide and water requires the
  equation and molecule views to react to Pick, which the requests specify.
- The tally recolours itself from the coefficients; no table component is needed.
- Camera lists ids only; the molecules fade back when not framed, which is wanted in steps 3, 5 and 6.
- Each step's popup or caption text must stay under that action's length limit; split a long one into a popup plus
  a caption if a limit bites.
- Effects are per step, so the coefficients set by balance in step 5 do not carry into step 6 on their own. That is
  why steps 6 to 9 each restate the balance; without it the equation would fall back to all ones. This is the second
  entry in `Limitations.md`.
