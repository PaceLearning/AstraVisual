# Chemistry round two: findings

The second chemistry lesson, why it was chosen, how the first lesson leads into it, and a storyboard for the mockup
page. The new pieces are specified in `Requests.md`; what the library still cannot do is in `Limitations.md`.

## The concept: ionic and covalent bonding, and why structure decides melting point

The lesson is Stage 3 of the round one path (bonding) carried through to its payoff in Stage 5 (states of matter):
sodium gives an electron to chlorine and the ions attract into a giant lattice, while carbon shares pairs with
hydrogen and makes small separate molecules. Then the same heat is applied to both, and the lattice only shakes while
the methane molecules fly apart. The learner leaves able to answer the question the board opens with: salt melts at
801 C and methane at -182 C, so why are they so far apart?

Working title for the page: "Why salt is a rock and methane is a gas".

### Why this concept

- It is the concept where the round one pieces have the most left to show. Round one's lesson used the atom for one
  count (oxygen to the oxide ion), the particles box for one heat without a change of state, and never used move.
  This lesson uses the atom for a real transfer between two atoms, the particles box for a full change of state, the
  move action to bring two ions together, and the molecule and equation as the bridge back to round one.
- It is where learners go wrong in ways a board can fix. The three classic misconceptions are that the ionic bond is
  the electron transfer (it is the attraction afterwards), that NaCl is a molecule (it is a lattice and the formula is
  a ratio), and that boiling methane breaks its C to H bonds (it breaks the weak pulls between molecules). Each one is
  a picture, not a sentence: a transfer followed by a pull, a crowd of ions with no pairs in it, and molecules that
  stay whole while they fly apart. Steps 4, 5 and 11 below each show one.
- The alternatives were weaker for this round. Equilibrium needs a shift on the particles box and a step model that
  keeps state far more than this lesson does, and it is mostly a counting story the equation already told. Reaction
  rates would reuse the profile and catalyse that round one's steps 10 and 11 already showed. States of matter alone
  would use the particles box well but nothing else.

### How round one leads into it

Round one ended its bonding detour with "take two, or share two": the oxygen atom picked on its outer shell, counted
to 10 for the oxide ion, and the remark that carbon and hydrogen share instead, one stick per pair. This lesson opens
that remark into the whole idea. It also starts where round one's last step stopped: round one heated a gas box to say
collisions clear the hump; this lesson heats two solids to say what melting is. The balancing skill comes back in one
step (2 Na + Cl2 to 2 NaCl), so the learner sees that an ionic formula is a ratio and not a molecule.

### Round one pieces it reuses

- atom: sodium and chlorine, picked on their outer shells, and the two ends of the new transfer.
- molecule: methane as sticks, picked atom by atom to show the molecule stays whole.
- particles: methane frozen at -200 C, heated into a gas (with the two field changes in `Requests.md`).
- equation and balance: 2 Na + Cl2 to 2 NaCl.
- heat: on the particles box and on the new lattice.
- move (shared): the sodium ion sliding up to the chloride ion.

Not used: profile and catalyse, which belong to rates, where round one already showed them.

## Storyboard for the mockup page

Canvas 1300 by 750. Three rows: atoms and molecules on top, the symbols and the rule in the middle, the bulk pictures
at the bottom. Every box keeps at least 40 units from its neighbours and from the canvas edge, and the layout leaves
three lanes free for step views, because the linter does not see them (see `Limitations.md`):

- Lane A, y 340 to 420 across the board: captions under the atoms, the dot and cross diagram and the methane
  molecule, and a banner above the equation.
- Lane B, x 240 to 420 between the two atoms: the path of the transferred electron and of the sodium ion's move. No
  view is placed here.
- Lane C, x 320 to 700 at y 560 to 730, right of the lattice: popups at the lattice.

### Components

| id | type | at (x, y) | size (w, h) | fields |
| --- | --- | --- | --- | --- |
| heading | text | 40, 20 | 700, 60 | text "Why salt is a rock and methane is a gas", scale large |
| puzzle | callout | 780, 20 | 480, 80 | kind question, text "Salt melts at 801 C. Methane melts at -182 C. Why are they so far apart?" |
| sodium | atom | 40, 140 | 200, 200 | element Na, protons 11, neutrons 12, cross true (new field), label "sodium", colour violet |
| chlorine | atom | 420, 140 | 200, 200 | element Cl, protons 17, neutrons 18, label "chlorine", colour green |
| sharing | dotcross (new) | 720, 140 | 300, 200 | C at (50, 50) outer 4 cross; H at (50, 16), (84, 50), (50, 84), (16, 50) outer 1 each; bonds 1-2, 1-3, 1-4, 1-5; label "methane, dot and cross"; colour gray |
| methane | molecule | 1080, 140 | 180, 200 | round one's methane: C (50, 50), H (50, 15), (85, 50), (50, 85), (15, 50), four single bonds; label "methane, sticks"; colour gray |
| salt | equation | 40, 420 | 580, 100 | reactants Na, Cl2; products NaCl; no tally; colour ink |
| rule | callout | 720, 420 | 540, 100 | kind tip, text "A shared pair is a covalent bond. It is strong, but it holds one molecule together, not one molecule to the next." |
| crystal | lattice (new) | 40, 560 | 280, 170 | cation "Na^+", anion "Cl^-", rows 4, columns 6, label "salt, a giant lattice", colour violet, other green |
| frozen | particles | 700, 560 | 240, 170 | state solid, count 20, shape molecule (new), forces true (new), label "methane at -200 C", colour gray |
| compare | table | 980, 560 | 280, 170 | columns ["", "salt", "methane"]; rows ["held by", "ions, all round", "weak pulls"], ["unit", "none, giant", "molecule"], ["melts", "801 C", "-182 C"] |

The boxes: heading 40 to 740 by 20 to 80 and puzzle 780 to 1260 by 20 to 100; row one at y 140 to 340 holds sodium
40 to 240, chlorine 420 to 620, sharing 720 to 1020 and methane 1080 to 1260; row two at y 420 to 520 holds salt 40
to 620 and rule 720 to 1260; row three at y 560 to 730 holds crystal 40 to 320, frozen 700 to 940 and compare 980 to
1260. No two boxes overlap, there are no lines, and everything is inside the canvas, so the board should lint clean.

Places used by actions: the move in step 4 ends at (220, 140), so sodium's box runs 220 to 420 and touches chlorine's at the edge. Lattice positions count row by row from the top
left, so position 9 is row 2, column 3, an inner Na+ with a neighbour on every side.

### Steps

1. Title "A rock and a gas". Camera: puzzle, crystal, frozen. Actions: highlight [puzzle]; popup at crystal "Salt
   stays solid until 801 C. Methane is a gas above -162 C." Teaching point: the puzzle. Both are made of atoms that
   follow the same outer shell rule from the first lesson, so the difference must be in how they hold together.

2. Title "What each atom wants". Camera: sodium, chlorine. Actions: count sodium 11; count chlorine 17; pick sodium
   [3]; pick chlorine [3]; caption at sodium "One outer electron. Losing one is easier than gaining seven."; caption
   at chlorine "Seven out of eight. One more fills the shell." Teaching point: the outer shell count decides what an
   atom does, as oxygen's did in the first lesson. Sodium's electrons are crosses and chlorine's dots, so the next
   step can be followed. The two counts only restate the neutral atoms so Previous from step 3 shows them right.

3. Title "Sodium gives, chlorine takes". Camera: sodium, chlorine. Actions: transfer from sodium to chlorine,
   electrons 1, side right; caption at chlorine "The cross is sodium's electron. Now both outer shells are
   full." Teaching point: one electron moves, in order: it leaves sodium, crosses the gap, lands on chlorine, then the
   badges read + and -. The cross among chlorine's dots is the dot and cross convention, and it shows where the
   electron came from.

4. Title "Opposites pull". Camera: sodium, chlorine, salt. Actions: move sodium to (220, 140), seconds 1.5; pulse
   [sodium, chlorine]; banner at salt "The pull between the ions is the ionic bond." Teaching point: the bond is the
   electrostatic attraction, not the transfer. The sodium ion slides up to the chloride ion (its two shells end about
   24 units short of chlorine's third). The atoms keep their transferred electrons from step 3.

5. Title "Not a pair, a crowd". Camera: crystal, sodium, chlorine. Actions: highlight [crystal]; pick crystal [9];
   popup at crystal "This Na+ is pulled by Cl- on every side, and they by more Na+. No molecule, one giant
   structure." Teaching point: there is no NaCl pair inside salt. Every ion is held by all its neighbours, so a
   lattice is held together everywhere at once.

6. Title "The formula is a ratio". Camera: salt, crystal. Actions: balance salt [2, 1, 2]; pick salt [3]; banner at
   salt "NaCl: one Na+ for every Cl-, not a molecule." Teaching point: the balancing skill from the first lesson, and
   what an ionic formula means. The banner sits in lane A.

7. Title "Carbon shares instead". Camera: sharing. Actions: join sharing; caption at sharing "Carbon has four outer
   electrons and needs eight. Each hydrogen brings one, and they share them in pairs." Teaching point: non metals
   cannot easily give electrons away, so they share. The circles slide together and each pair settles where they
   overlap.

8. Title "Shared pairs count twice". Camera: sharing. Actions: pick sharing [1, 2]; caption at sharing "Inside
   carbon's circle: 8. Inside hydrogen's: 2. A shared pair counts for both atoms." Teaching point: the pick badge
   counts every electron inside each picked circle, shared ones included, which is why sharing fills both shells at
   once.

9. Title "A pair is a stick". Camera: sharing, methane. Actions: pick sharing [1, 2]; pick methane [1, 2]; caption at
   methane "One shared pair, one stick. Four pairs, four bonds." Teaching point: the dot and cross picture and the
   stick picture from the first lesson are the same molecule. The caption under methane sits in lane A.

10. Title "The same heat, twice". Camera: crystal, frozen. Actions: heat crystal level 45; heat frozen level 45 state
    gas; popup at crystal "The same heat. The ions only shake. The methane molecules fly apart." Teaching point: the
    lattice is held everywhere by strong pulls; the methane solid is held only by weak pulls between molecules, which
    a little heat breaks. The faint force ticks in the frozen box thin out and vanish as it melts and boils.

11. Title "Boiling breaks the weak pulls, not the bonds". Camera: frozen, methane, rule. Actions: heat frozen level 45
    state gas; pick methane [1, 2, 3, 4, 5]; highlight [rule]; caption at methane "Every particle in the gas is still
    a whole CH4. Only the pulls between molecules broke." Teaching point: the misconception step. The particles in the
    box are drawn as small molecules, so the learner sees them leave whole; the sticks in the molecule stay.

12. Title "The answer". Camera: puzzle, crystal, compare. Actions: pick compare [1, 2, 3]; glow [compare] colour
    green; mark [puzzle] kind check; popup at crystal "Ionic: a giant lattice, strong pulls everywhere. Methane: strong
    bonds inside, weak pulls between." Teaching point: structure, not the strength of one bond, decides melting point.
    The popup goes in lane C because the right of compare and the right of puzzle are both off the canvas.

### Notes for the agent writing the board JSON

- Every action is either existing (count, highlight, popup, caption, banner, pick, pulse, move, balance, heat, glow,
  mark) or from `Requests.md` (transfer, join). pick on sharing and crystal and heat on crystal need the new views to
  react to Pick and Heat, which the requests specify.
- The atoms keep their transferred electrons after step 3, the way they keep a count, so steps 4 and 5 show ions
  without restating. Step 2 restates the neutral counts for the same reason round one restated `count 8`.
- The move in step 4 goes back when the step ends. Step 5 shows the atoms apart again, which is acceptable because
  the lattice is the picture that matters there.
- The heat in step 10 lasts only that step, so step 11 restates it for the frozen box.
- Popups go only where the right side is free (lane C at the lattice); everywhere else the words are a caption into
  lane A or a banner above the equation. Popups stay under 120 characters, captions under 160, banners under 60; every
  text above fits.
- The board lints clean as laid out, but the linter checks neither the step views nor the move and transfer paths, so
  those lanes are kept free by hand.
