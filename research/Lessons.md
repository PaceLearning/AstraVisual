# The three lesson pages

Each lesson is a page under `samples/AstraVisual.Sample/Components/Pages/Lessons/` holding its board as a raw string
and rendering the shared `Components/Lessons/Lesson.razor`, which checks the JSON with `BoardChecker`, fills the window
with the board (`Fill`, no tool, so it can only be panned and zoomed), floats a header with the subject and the board's
title, and puts the teacher's panel under the board: Previous and Next, the step's title, "n of N" and the step's
`notes` as a readable paragraph. The left and right arrow keys press the buttons too, through `wwwroot/lesson.js`.
When the checker refuses the JSON, the problems list (path and message) shows in the middle of the window instead of
the board. `/lessons` lists the three.

Every page was fetched from a server built into `build/out` on port 5177: HTTP 200, no problems list, and one
`av-component` box per component plus the first step's action view.

## Chemistry: `/lessons/chemistry`, "Burning methane"

Canvas 1400 by 870, 11 components, 12 steps.

Components: `text` heading; `equation` burn (CH4 + O2 to CO2 + H2O with the tally); `note` rule; `callout` ratio;
four `molecule` pieces (methane, oxygen, dioxide, water); `atom` oxy (oxygen, 8 protons and 8 neutrons); `profile`
energy (CH4 + 2 O2 to CO2 + 2 H2O, delta -60, barrier 35); `particles` gas (a gas of methane with a 65 percent share
of oxygen in red).

Actions used: balance, pick (equation terms, molecule atoms, atom shells, profile parts), count (the atom's
electrons), catalyse, heat, highlight, caption, popup, point, mark, glow, appear, pulse.

Steps:

1. Methane burns: the equation as a sentence, the molecules as its words, two red rows in the tally as the problem.
2. What an oxygen atom wants: shell 2 picked, six outer electrons, two empty places.
3. Take two, or share two: count to 10 makes the oxide ion; carbon and hydrogen share instead, one stick per pair,
   which is why O2 has a double bond and water two singles (atoms picked on both molecules).
4. Read a formula: CH4's carbon picked in the equation and the drawing; a subscript is the molecule's identity.
5. Count both sides: the tally; carbon agrees (picked on both sides), hydrogen and oxygen do not.
6. Fix hydrogen with a coefficient: balance 1, 1, 1, 2; the 2 multiplies the whole water.
7. Oxygen moved, count again: balance 1, 2, 1, 2; every row green.
8. Balanced: tick and green glow on the equation, the ratio callout appears, the recipe reading.
9. What the 2 means: the two molecules pulse, the hand points at the rule note; O4 would be a new substance.
10. Where the heat comes from: the profile's ledges and energy change arrow picked; exothermic.
11. Why it needs a match: the hump and Ea arrow picked, catalyse to 45 percent; a catalyst lowers the hump, not the drop.
12. Why a flame keeps itself going: heat the gas box to 90; faster collisions clear the hump, the reaction feeds itself.

Workarounds and notes:

- The equation and the atom keep their last balanced coefficients and counted electrons after a step ends, so going
  backwards would show a later state. Steps 1, 4 and 5 restate `balance [1, 1, 1, 1]` and steps 2 and 4 restate
  `count 8`, so Previous shows the right picture; later steps restate the balanced coefficients as the brief asks.
- A banner above the equation would have overlapped the heading, so the first step's point is a caption under it.
- A note takes no effects (its view is not an `EffectsView`), so the rule is pointed at rather than highlighted, and
  the ratio is a callout so it can `appear`.
- The equation has no label: with the tally on, the 200 unit height is all the descriptor promises for the row.

## Biology: `/lessons/biology`, "Crossing the membrane"

Canvas 1400 by 900, 18 components, 12 steps.

Components: `text` heading, outside, inside; `membrane` (vertical, a glucose channel and a sodium pump); `crowd`
o2out, o2in, o2one, glucose, waterout, waterin, naone, naout, nain; `cell` cellpic (animal: membrane, cytoplasm,
nucleus, mitochondrion, ribosome); `list` ways; `counter` atp; `dna` gene (ATGGCATTCGAA in codons); `punnett` cross
(Ff by Ff).

Actions used: pick (cell parts, membrane channels, list items, bases, Punnett cells), count (crowds and the counter),
move (a single oxygen on repeat, the glucose through the channel, a sodium ion through the pump), unzip, highlight,
popup, caption, point, banner, shake, mark, glow.

Steps:

1. Every cell is wrapped: the cell's membrane picked and pointed at.
2. One wall, two sides: the bilayer, why small uncharged things slip through.
3. More here than there: 12 against 2 oxygen, a gradient is only a difference in crowding.
4. Diffusion: both crowds count to 7 while one oxygen crosses on repeat; free, stops at balance.
5. Osmosis: the water crowds count to 7; water diffusing is osmosis.
6. Too big to slip through: glucose shakes and wears a cross; large and polar, refused.
7. A door in the wall: the glucose channel picked open, the glucose moves through it; facilitated diffusion.
8. Uphill costs energy: the pump picked, a sodium ion moves from 3 to 10, the ATP counter counts to 1.
9. One rule: all four ways picked, the banner "Downhill is free. Uphill costs ATP."
10. The door is written in a gene: the nucleus picked on the cell, the gene unzips from base 4 with the start codon picked.
11. When the gene is broken: F and f for the CFTR channel, three Punnett cells filled.
12. One child in four: the fourth cell, the square glows red; ff is cystic fibrosis.

Workarounds and notes:

- `particles` from the storyboard is `crowd`, as `Built.md` says.
- The membrane writes each channel's name to its left at the channel's height, so the single glucose molecule sits
  left of that text and ten units above the gap's centre (still inside the 40 unit gap), and the sodium ion's move ends
  at (260, 410) for the same reason.
- A popup beside the membrane would land on the inside crowds, so step 2's popup hangs on the "Inside the cell" text,
  and the glucose steps use `point` (left of the molecule, left of the list) since the right of both is taken.
- The one rule banner is placed at a point (860, 720) in the free space right of the Punnett square; the camera
  frames action views too, so it is in shot.
- `population` with `shift` was left out: the lesson is membrane transport and nothing in it is a population changing
  its mix; a forced step would have taught nothing. The other five biology pieces are all used.

## Programming: `/lessons/programming`, "Binary search, traced"

Canvas 1400 by 840, 10 components, 11 steps.

Components: `text` heading; `code` search (the eleven line Python function); `array` a (ten sorted numbers); `note`
goal; `vars` state (lo, hi, mid, target); `calls` stack; `window` out (a terminal); `callout` why; `tree` bst (the
same numbers as a binary search tree); `chain` list (the first six numbers as a linked list).

Actions used: pick (code lines, array cells, chain nodes, tree nodes in visit order), pointer (lo, mid, hi over the
array; cur over the chain), set (the locals), frames (the call stack on every step), print, highlight, popup, caption,
glow, mark.

Steps:

1. The problem: the array highlighted, line 1 picked; the array is sorted, which is the whole trick.
2. Call the function: a search frame appears on the stack with its target; the terminal waits.
3. Set the bounds: lo 0 and hi 9 as pointers, in the table and in the frame.
4. Pick the middle: lines 3 and 4, mid 4 in violet, a[4] tinted; integer division.
5. Compare: lines 5 and 7; one comparison rules out five cells.
6. Move lo up: line 8, lo slides to 5, the five dropped cells tinted.
7. Second round: lines 4, 7 and 10; mid 7, a[7] too big, hi drops to 6.
8. Found: lines 4, 5 and 6; mid 5, the array glows green, the table gets a tick, the frame is tagged "returns 5".
9. The answer and the count: the frame is gone, the terminal prints 5, the complexity callout highlighted.
10. Why not a linked list: cur over node 5 with every node picked; no jumping to the middle.
11. The same idea, as a tree: 16, 56 and 23 picked in order; each step drops a subtree.

Workarounds and notes:

- Every step restates its pointers, locals and frames, since effects are per step.
- Popups to the right of the code would land on the array, and to the right of the locals on the call stack, so the
  trace's text goes under the code, the locals and the array as captions; popups are used where the right side is free
  (the array, the chain, the tree).
- In the tree, 8 has only the child 12, 23 only 38 and 72 only 91; the tree view draws a lone child straight under its
  parent, so the side is not visible. The notes do not rely on it.
- The chain holds six numbers rather than ten, since a chain takes at most 8 items.

# Round two

Three second lessons, one per subject, built from each researcher's `round2/Findings.md` storyboard and the pieces in
`round2/Built.md`. Each page holds its board as a raw string and renders the shared `Lesson` component, which now also
runs the `BoardLinter`. `/lessons` lists them under a "Second lessons" heading after the first three.

Every page was fetched from a server built into `build/out` on port 5177: HTTP 200, no problems list, no layout
warning, and one `av-component` box per component plus the first step's popup (chemistry 12 for 11 components, biology
9 for 8, programming 10 for 9). All three passed the checker and the linter on the first run. The checker and the
linter do not see step views, move paths or the transfer, so the lanes the storyboards keep free for them were kept
free by hand; the animations were not watched in a browser.

## Chemistry: `/lessons/chemistry-2`, "Why salt is a rock and methane is a gas"

Canvas 1300 by 750, 11 components, 12 steps, laid out exactly as the storyboard's table.

Components: `text` heading; `callout` puzzle (question) and rule (tip); `atom` sodium (crosses, violet) and chlorine
(dots, green); `dotcross` sharing (methane); `molecule` methane (sticks); `equation` salt (Na + Cl2 to NaCl, no tally);
`lattice` crystal (Na^+ and Cl^-, 4 by 6); `particles` frozen (solid methane, molecule shape, forces); `table` compare.

Actions used: transfer, join, move, heat (on the lattice and the particles box), balance, pick (atom shells, lattice
ions, dot and cross atoms, molecule atoms, equation terms, table rows), count, highlight, pulse, glow, mark, popup,
caption, banner.

Steps:

1. A rock and a gas: the puzzle highlighted; salt melts at 801 C, methane is a gas above -162 C.
2. What each atom wants: both outer shells picked; one electron to lose against one to gain.
3. Sodium gives, chlorine takes: one cross transfers, then the badges read + and -.
4. Opposites pull: the sodium ion slides up to the chloride ion; the bond is the attraction, not the transfer.
5. Not a pair, a crowd: an inner Na+ picked in the lattice with its four pulls; no molecule, one giant structure.
6. The formula is a ratio: balance 2, 1, 2 and NaCl picked; one Na+ for every Cl-.
7. Carbon shares instead: the dot and cross diagram joins; each pair forms where the circles overlap.
8. Shared pairs count twice: carbon and one hydrogen picked, badges 8 and 2.
9. A pair is a stick: the same atoms picked on the dot and cross and the stick molecule.
10. The same heat, twice: heat 45 on both; the lattice only jiggles, the methane boils into a gas.
11. Boiling breaks the weak pulls, not the bonds: the gas restated, every methane atom picked, the rule highlighted.
12. The answer: the table's three rows picked and glowing green, the puzzle ticked.

Workarounds and notes:

- Step 4 pulses only chlorine, not both atoms. `pulse` and `move` both set the CSS `animation` on the same `Fx`
  wrapper, and `.moving` only overrides the animation name, so a pulse on the moving sodium would lose the pulse and
  likely make the travel loop forever (the pulse's infinite iteration count stays). This is read from
  `Fx.razor.css`, not watched; it is worth fixing in `Fx` so the two can combine.
- The captions in steps 9 and 11 belong under the stick methane, but a caption under it (x 1080) up to 280 wide would
  run past the canvas's right edge, so they are placed at (1000, 356), in lane A under the two methane pictures.
- The equation keeps its last coefficients, so steps 1, 4 and 5 restate `balance [1, 1, 1]` and steps 6 to 12
  restate `[2, 1, 2]`; Previous then shows the right equation. Step 1 also restates `count` 11 and 17 on the atoms, as
  step 2 does, so going back from a later step does not leave the ions on the board.
- `join` uses 1.5 seconds rather than the default 1.2, so the coming together can be followed while I talk.

## Biology: `/lessons/biology-2`, "Why the peppered moth turned black"

Canvas 1300 by 750, 8 components, 11 steps, laid out exactly as the storyboard's table.

Components: `text` title; `population` moths (pale and dark on bark, tone 15) and genes (dark CC, dark Cc with a yellow
core, pale cc); `sticker` bird; `counter` gen; `punnett` cross (Cc by Cc, recessive yellow); `list` ways (the four
things selection needs); `trend` share (dark moths over ten model generations, the clean air event at 7).

Actions used: tone, cull, shift, move (the bird, on repeat), count, pick (Punnett cells, list items, trend points),
hide, appear, highlight, popup and banner at places.

Steps:

1. One species, two looks: variation is there before anything selects.
2. Dark is one gene: three Punnett cells fill dark; C is dominant.
3. Pale hides inside dark: the fourth cell fills pale; a dark moth can carry c.
4. The trees go black: tone 85; the background changed, not the moths.
5. The birds choose: the bird swoops on repeat, cull 18 pale and 1 dark; selection is particular individuals dying.
6. The survivors breed: shift to 34 and 6, generation 2, the first two trend points.
7. Generation after generation: shift to 4 and 36, generation 6, the S curve to point 6.
8. No moth changed: the misconception named and answered in a banner.
9. What the birds cannot see: the genes population appears; 17 dark moths are Cc carriers.
10. Clean air: tone 15, shift to 26 and 14, generation 10, the whole trend with the clean air mark.
11. One rule: variation, inheritance, uneven survival, time, with the square, the trend and the list all shown.

Workarounds and notes:

- The genes population is hidden on steps 1 to 8 (it has no canvas outline, so `hide` hides it cleanly) and pops in
  with `appear` on step 9, so it is not on the board before the lesson asks about genes.
- The storyboard counted the generation only on steps 4, 5, 6, 7 and 10; steps 8, 9 and 11 also restate `count gen`
  (6, 6 and 10), since a counter falls back to its own value 1 on a step that does not count it. The count runs up
  from 1 again each time it is restated.
- Step 11 restates the Punnett picks and the trend picks as well as the tone and the shift, so the summary shows the
  final state of every piece it frames.
- Popups and banners use places, as the storyboard says, because the right of the moths holds the bird and the counter.

## Programming: `/lessons/programming-2`, "Recursion, traced on fib(4)"

Canvas 1300 by 760, 9 components, 11 steps, laid out exactly as the storyboard's table.

Components: `text` title; `code` fib (the eight line Python function); `calls` stack; `tree` calltree (the nine calls of
fib(4)); `note` rule; `counter` count; `window` out (terminal); `array` memo; `callout` why.

Actions used: frames (with `key`, `line` and `returns`), reveal, tint (tree and code), badge, pick (code lines, tree
nodes in call order, a memo cell), pointer, count, print, set, hide, appear, highlight, popup (always at the tree, in
the lane right of it) and caption (always under the stack).

Steps:

1. One function that calls itself: the note's definition in Python, and a guess at how many calls.
2. A call makes a frame: fib(4)'s frame with its own n, the root of the call tree.
3. Down the left side: four frames paused on line 4; the stack is the path from the root to the running call.
4. The base case: fib(1) returns 1 at once; the stack at its deepest.
5. Back into the caller: the 1 drops into fib(2)'s a, fib(2) resumes on line 5 and calls fib(0).
6. A frame finishes: fib(2) returns a + b on the way back up.
7. Up and down again: fib(3) returns 2; the stack rises and falls many times.
8. The same work again: a second fib(2) redoes a finished subtree.
9. fib(4) is 3: every node green with its returned value; the answer built from the leaves up.
10. Printed, and counted: 3 printed, 9 calls, the three repeated calls tinted red faint, the cost callout appears.
11. Remember the answers: memo filled and memo[2] picked, the call tree without the repeated subtree, 7 calls.

Workarounds and notes:

- Five popups in the storyboard were over the 120 character limit (steps 1, 3, 4, 8 and 11) and were shortened with
  the same meaning.
- `why` appears with `appear` on step 10 and `memo` on step 11 after being hidden, so each pops in when its idea
  arrives; step 11 restates the printed 3.
- The board JSON was written from a small generator so the restated frames, tints and badges on every step stay
  consistent; the page holds the resulting JSON like the others.
- The tree's pick badges (call order) and the green return badges sit on opposite corners of each node, as `Built.md`
  says, so both read at once.

## Pieces that misbehaved

None showed a problem in the checker, the linter or the prerendered first steps. The one suspected clash is `pulse`
with `move` on the same component, described under chemistry; it was avoided rather than seen.
