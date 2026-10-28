# Biology on AstraVisual boards: findings

How biology is taught from zero to hero on a hand drawn board, what each stage must show, which of today's pieces
already carry it, and which new pieces it needs. The new pieces are specified in `Requests.md`; what no piece can fix
is in `Limitations.md`.

## How biology differs from the demo board

The demo board is a diagram of boxes and arrows that a step lights up. Biology is mostly about things that move and
things that change: a molecule crossing a membrane, blood going round, a strand unzipping, a population shifting over
generations, a cell splitting. A static diagram with highlights teaches the names of parts; it does not teach the
process. So the stages below lean on three ideas that the library can do today or with a small addition:

- Motion by effect. A view can slide itself with a CSS transform while an effect is on. One new step action, `move`,
  turns that into a teaching tool: "this particle goes from here to there while the step plays". Repeated, it is a
  shuttle; with bends, it is a loop of blood or a ribosome walking a strand.
- Change by number. The `count` action already tweens a counter. A component that draws N things (particles, dots in
  a population) and reacts to the same `CountTo` effect turns a number change into a visible change in a crowd.
- Reveal by pick. `pick` already lights up parts by position. A cell with named organelles, a membrane with channels,
  a DNA ladder with rungs, a Punnett square with cells can all be revealed part by part with the action that exists.

Where a process has stages that a component cannot show by effect alone (mitosis), the pattern is a filmstrip: several
copies of the component side by side, one per stage, and the camera walks along them.

## The path, in eleven stages

### Stage 1: Cells, the unit of life

Concept. Everything alive is made of cells; a cell has parts with jobs; plant, animal and bacterial cells differ.

The picture. An animal cell and a plant cell side by side, each a soft blob (a rounded box for the plant) with its
organelles drawn inside: nucleus, mitochondria, ribosomes, endoplasmic reticulum, golgi, and for the plant a wall, a
chloroplast and a big vacuole. A bacterium below, smaller, with a loop of DNA and no nucleus.

Step by step. Step one frames the animal cell and names the membrane (the edge). Each following step picks one organelle,
its label appears, and a popup says its job in one line ("mitochondrion: burns sugar for energy"). Then the camera
moves to the plant cell and picks only what is new (wall, chloroplast, vacuole). Last step frames both and a banner
says the one difference that matters at this level: plants make their own sugar.

Existing pieces. `text` for titles, `frame` to group, `popup` and `caption` for jobs, `highlight`, `number` to count the
organelles off, `table` for a plant versus animal comparison at the end.

New pieces. `cell` (component): kinds animal, plant, bacterium; a list of parts drawn in fixed places; a step picks
parts by position and the picked ones brighten and show their label.

### Stage 2: The membrane and transport

Concept. The membrane is a fat bilayer that lets some things through and not others. Things move down a concentration
gradient for free (diffusion, osmosis for water, facilitated diffusion through channels) and up it only with energy
(active transport through pumps).

The picture. A vertical membrane down the middle of the board, outside on the left, inside on the right. Clouds of
particles on both sides with different counts. Channels and a pump drawn in the membrane. A single particle crossing.

Step by step. See the storyboard at the end of this file; this is the chosen mockup lesson.

Existing pieces. `text`, `counter` with `count` for ATP, `list` with `pick` as a running summary, `popup`, `caption`,
`point`, `shake` for "turned away", `banner`.

New pieces. `membrane` (component), `particles` (component that reacts to `count` and `move`), `move` (step action).

### Stage 3: Energy, photosynthesis and respiration

Concept. Photosynthesis takes carbon dioxide and water, uses light, and makes glucose and oxygen in the chloroplast.
Respiration takes glucose and oxygen and releases energy as ATP, with carbon dioxide and water out, in the
mitochondrion. One is the reverse of the other as flows of matter; energy goes in one and comes out of the other.

The picture. A plant cell with the chloroplast picked, a sun sticker above, particle clouds of CO2 and water outside
moving in, glucose and oxygen moving out. Beside it a mitochondrion (an animal cell with only the mitochondrion picked,
or the same plant cell on a later step) with glucose and oxygen moving in and an ATP counter counting up. The word
equation in a `text` component under each.

Step by step. Frame the plant cell, pick the chloroplast. Move the CO2 cloud and the water cloud to the chloroplast
while the sun sticker pulses. Next step: move glucose and oxygen out, type the equation. Then the mitochondrion: move
glucose and oxygen in, count ATP from 0 to about 30, move CO2 and water out. Final step frames both cells with an
arrow from the chloroplast's outputs to the mitochondrion's inputs: the cycle of matter, and a banner "energy enters
as light and leaves as heat and work".

Existing pieces. `sticker` (sun, fire), `arrow`, `counter` with `count`, `text` with `type`, `pulse`, `bars` for
"where the energy goes".

New pieces. `cell` with pick, `particles`, `move`.

### Stage 4: DNA, the molecule

Concept. DNA is a ladder of four bases where A pairs with T and C with G; the order of bases is the information; the
ladder twists into a double helix; it is packed into chromosomes in the nucleus.

The picture. A flat ladder with a short sequence on one rail and its complement on the other, each rung coloured by
base. One rung picked out to show the pairing rule. A cell beside it with the nucleus picked, to say where it lives.

Step by step. Show the top strand alone (a `dna` with `show: top`), pick base 1, popup "A always pairs with T". Next
step pick bases 1 and 2, the complement of base 2. Then show the full ladder (a second `dna` with `show: both`, since a
field cannot change between steps). Then a third `dna` with a different sequence and a caption: "a different order, a
different gene". Finally the cell with its nucleus picked and a caption "two metres of this, packed into 46
chromosomes".

Existing pieces. `text`, `caption`, `popup`, `pick`, `table` for the pairing rule (A to T, C to G), `cell` from stage 1.

New pieces. `dna` (component) reacting to `pick` by rung position.

### Stage 5: Replication

Concept. Before a cell divides it copies its DNA: the ladder unzips, each old strand is a template, new bases pair onto
each, and the result is two identical ladders, each half old and half new.

The picture. A ladder that unzips from the left like a fork; two new ladders beneath it with the new strand in a
different colour.

Step by step. Frame the ladder, popup "the enzyme helicase pulls the rungs apart". Next step: `unzip` from base 1 (all
of it) so the rails part. Then two new `dna` components appear under the fork (`appear`), with captions "old top, new
bottom" and "new top, old bottom". Final step frames all three with the banner "semi conservative: each copy keeps one
old strand".

Existing pieces. `appear`, `caption`, `banner`, `arrow` from the parent ladder to the two copies, `number`.

New pieces. `dna`, `unzip` (step action, applies an `Unzip` effect that only `dna` reacts to).

### Stage 6: From gene to protein

Concept. Transcription copies a gene into messenger RNA (U instead of T) in the nucleus; translation reads the mRNA
three bases at a time (codons) at a ribosome and joins one amino acid per codon into a protein.

The picture. A DNA ladder on top; an RNA strand beneath it with codons grouped in threes; a small codon table; a growing
chain of amino acids (an `array`); a ribosome (a `tag` or `sticker`) that walks along the mRNA codon by codon.

Step by step. Pick bases 1 to 3 of the DNA and bases 1 to 3 of the RNA, popup "T becomes U". Next steps pick each codon
of the mRNA in turn, pick the matching row of the codon table, pick the matching cell of the amino acid array, and
`move` the ribosome tag from codon to codon. Last step: the whole chain, caption "the order of bases set the order of
amino acids, and that order folds into a shape".

Existing pieces. `table` with `pick` (codon table), `array` with `pick` (amino acid chain), `tag` or `sticker` as the
ribosome, `arrow`, `popup`, `number`.

New pieces. `dna` with kind rna and codon grouping, `move` for the ribosome.

### Stage 7: Cell division

Concept. Mitosis makes two identical cells: the copied chromosomes condense, line up in the middle, are pulled to the
two ends, and the cell pinches in two. Meiosis makes four cells with half the chromosomes, for sex cells.

The picture. A filmstrip of five cells, left to right: interphase, prophase, metaphase, anaphase, telophase, with the
chromosomes drawn in the state of that phase. Arrows between them. For meiosis, the same strip but ending in four.

Step by step. The camera walks the strip one cell per step, each with a caption naming the phase and a popup saying what
moves. The last step frames the whole strip and `highlight`s all five. The library cannot change a cell's phase during
a step, so one `cell` per phase is the only way; this is a limitation but also a fine teaching picture.

Existing pieces. `arrow`, `caption`, `popup`, `number`, `highlight`, `frame` around the strip.

New pieces. `cell` with an optional `phase` field that draws the chromosomes in that phase (requested as a second pass
on the cell component).

### Stage 8: Inheritance

Concept. Genes come in versions (alleles); each parent gives one; dominant versions show over recessive ones; a Punnett
square predicts the ratio of offspring.

The picture. Two `person` figures as parents with `tag`s showing their alleles (Bb and Bb). A Punnett square with the
gametes along the top and the side and four empty cells. A `bars` chart of the outcome: 3 brown to 1 blue.

Step by step. Frame the parents, popup "each gives one allele". Next step, pick cell 1 of the square and it fills with
BB. Then cells 1 and 2, then 1 to 3, then all four. Then pick bars and caption "three in four show the dominant trait".
Final step a question callout: "what if one parent is bb?" and a second square that fills in one go.

Existing pieces. `person`, `tag`, `bars` with `pick`, `callout` kind question, `caption`, `counter` for "1 in 4".

New pieces. `punnett` (component) that fills cells as they are picked.

### Stage 9: Evolution by natural selection

Concept. Individuals vary; some variations survive and breed more in their environment; over generations the
population shifts. Mutation feeds variation; selection sorts it.

The picture. A population of dots in two colours (light and dark moths); a bird sticker; the same population over
generations with the dark share growing as the trees darken. A `bars` chart of the share per generation.

Step by step. Frame generation 1: 80 light, 20 dark, caption "the trees are pale, birds see the dark ones". A `note`
says "soot darkens the trees" and the bird sticker bounces. Then each step `shift`s the population (60 light 40 dark,
then 40 and 60, then 20 and 80) with the bars picked to that generation and a generation counter counting up. Last
step a banner "nothing in a moth decided to change; the birds removed the visible ones".

Existing pieces. `sticker`, `bars` with `pick`, `note`, `strike` to remove the eaten ones, `counter` for the generation
number with `count`, `banner`, `callout`.

New pieces. `population` (component) with its `shift` step action.

### Stage 10: Ecosystems, food webs and cycles

Concept. Energy enters as sunlight, flows producer to consumer to decomposer and is lost as heat at each step (about
ninety per cent); matter cycles (carbon, water, nitrogen). Removing one species shifts others.

The picture. A food web of stickers (grass, rabbit, fox, owl, mouse, mushroom) joined by arrows pointing the way the
energy goes. An energy pyramid as a `stack` with four layers. A carbon cycle as a loop of arrows between air, plant,
animal, soil and a factory, with a carbon particle going round.

Step by step. Build the web one arrow per step with `appear` on the eaten and the eater. Then `strike` the fox and a
popup asks what happens to rabbits; the next step bounces the rabbit sticker and `count`s a rabbit counter up. The
pyramid: pick layer 4, then 3, then 2, then 1, with a counter counting 10000 to 1000 to 100 to 10 kJ. The cycle: a
carbon `particles` of count 1 `move`s around the loop with `repeat`.

Existing pieces. `sticker`, `arrow`, `stack` with `pick`, `strike`, `bounce`, `counter` with `count`, `frame`,
`popup`, `link`.

New pieces. `particles` with `move` for the carbon atom going round; nothing else.

### Stage 11: Body systems, circulation and nerves

Concept. The heart is a double pump: right side to the lungs to pick up oxygen, left side to the body to deliver it.
Nerves carry signals as a wave of electrical change along a long cell and chemical jumps between cells.

The picture. The heart as four chambers (four `card`s in a 2 by 2 block, or `circle`s), lungs and body as `card`s above
and below, arrows for the vessels. Blood as a red particle cluster moving around the left loop and a blue one moving
around the right loop, with `repeat`. For nerves: a neuron drawn from a `circle` (cell body), a `line` (axon) and a
`tag` for the synapse; a single particle moving along the axon and glowing; a second neuron after the gap.

Step by step. Heart: frame the four chambers, number them in flow order. Then move a blue cluster from the body card
through the right atrium and ventricle to the lungs (a `move` with `via` points), popup "poor in oxygen". Then a red
cluster from the lungs through the left side to the body. Then both at once with `repeat` and the heart cards `pulse`.
A `counter` of beats per minute. Nerves: pick the cell body, popup "a stimulus"; move the signal particle along the
axon; at the synapse, `appear` a cluster of neurotransmitter particles and move them across the gap; the second neuron
glows.

Existing pieces. `card`, `circle`, `arrow`, `line`, `tag`, `pulse`, `glow`, `counter` with `count`, `number`, `appear`,
`popup`.

New pieces. `particles` with `move` (with `via` and `repeat`). The lack of flow along the lines themselves is the first
limitation in `Limitations.md`.

## Which pieces each stage needs

| Stage | New pieces |
| --- | --- |
| 1 Cells | cell |
| 2 Membrane | membrane, particles, move |
| 3 Energy | cell, particles, move |
| 4 DNA | dna |
| 5 Replication | dna, unzip |
| 6 Gene to protein | dna, move |
| 7 Division | cell (phase) |
| 8 Inheritance | punnett |
| 9 Evolution | population (with shift) |
| 10 Ecosystems | particles, move |
| 11 Body systems | particles, move |

`move` and `particles` serve six stages; `cell` serves three; `dna` serves three. That is the order they are asked for.

## The chosen lesson: crossing the membrane

One concept, eight steps, stage 2. It teaches the three ways across a membrane and the one rule under them: downhill
is free, uphill costs energy. It uses the three most useful new pieces (`membrane`, `particles`, `move`) and the
existing `count`, `pick`, `shake`, `popup`, `caption`, `point`, `banner`, `list`, `counter`, `text`.

### The board

Canvas 1300 by 700. Outside the cell is on the left, inside on the right, the membrane down the middle. Four rows of
traffic, top to bottom: oxygen, glucose, water, sodium. A running list of the ways across on the far right, an ATP
counter under it.

| Id | Type | At | Size | Fields |
| --- | --- | --- | --- | --- |
| outside | text | 150, 30 | 260 x 40 | text "Outside the cell", scale large |
| inside | text | 840, 30 | 260 x 40 | text "Inside the cell", scale large |
| membrane | membrane | 600, 80 | 80 x 540 | direction vertical, colour yellow, channels [ { kind channel, label "glucose channel" }, { kind pump, label "sodium pump" } ] |
| o2out | particles | 240, 100 | 240 x 110 | count 12, label "oxygen", colour red |
| o2in | particles | 800, 100 | 240 x 110 | count 2, label "oxygen", colour red |
| o2one | particles | 540, 130 | 50 x 50 | count 1, colour red |
| glucose | particles | 520, 235 | 50 x 50 | count 1, shape molecule, label "glucose", colour green |
| waterout | particles | 240, 310 | 240 x 100 | count 10, label "water", colour blue |
| waterin | particles | 800, 310 | 240 x 100 | count 4, label "water", colour blue |
| naout | particles | 240, 410 | 240 x 100 | count 10, shape ion, charge "+", label "Na+", colour violet |
| nain | particles | 800, 410 | 240 x 100 | count 3, shape ion, charge "+", label "Na+", colour violet |
| naone | particles | 730, 415 | 50 x 50 | count 1, shape ion, charge "+", colour violet |
| ways | list | 1060, 80 | 220 x 220 | title "Ways across", items [ "Diffusion", "Osmosis", "Facilitated diffusion", "Active transport" ], colour teal |
| atp | counter | 1080, 400 | 180 x 120 | value 0, unit "ATP", label "energy spent", colour orange |

The membrane's channels sit evenly along its length: with two channels, the first is centred at y 260 (80 + 540 / 3)
and the second at y 440 (80 + 2 x 540 / 3), as the `membrane` request promises. The glucose particle (50 high at y 235)
and the sodium particle (at y 415) are centred on them, so a `move` straight across the x axis goes through the gap.

### The steps

1. One wall, two sides. Camera: outside, membrane, inside. Actions: highlight [membrane]; popup at membrane "A double
   layer of fat molecules: heads that like water face out, tails that hate it face in. Small uncharged things slip
   through. Most things do not." Teaching point: the membrane is selective because of what it is made of.

2. More here than there. Camera: o2out, membrane, o2in. Actions: highlight [o2out, o2in]; caption at o2out "12 oxygen";
   caption at o2in "2 oxygen"; point at o2out "a concentration gradient". Teaching point: a gradient is only a
   difference in how crowded two places are.

3. Diffusion. Camera: o2out, membrane, o2in, ways. Actions: count o2out to 7; count o2in to 7; move o2one to { 700,
   130 } with repeat; pick ways [1]; popup at o2in "No energy spent. Random jostling carries more across from the
   crowded side than come back, until both sides match." Teaching point: diffusion is a net effect of random motion,
   and it stops at balance, not at empty.

4. Osmosis. Camera: waterout, membrane, waterin, ways. Actions: count waterout to 7; count waterin to 7; pick ways
   [2]; popup at waterin "Water diffuses too. The side with more dissolved stuff has less water in it, so water moves
   there. That is osmosis." Teaching point: osmosis is diffusion of water, nothing new.

5. Too big to slip through. Camera: glucose, membrane. Actions: shake [glucose]; popup at glucose "Glucose is large
   and polar. The fatty middle of the membrane turns it away." Teaching point: the gradient is downhill, but the wall
   says no.

6. A door in the wall. Camera: glucose, membrane, ways. Actions: pick membrane [1]; move glucose to { 720, 235 };
   pick ways [3]; popup at membrane "A channel protein opens a path for one kind of molecule. Still downhill, still
   free: facilitated diffusion." Teaching point: a channel changes what can cross, not which way it goes.

7. Uphill costs energy. Camera: naout, membrane, nain, naone, atp, ways. Actions: pick membrane [2]; move naone to
   { 480, 415 }; count atp to 1; pick ways [4]; popup at atp "From the side with 3 to the side with 10, against the
   gradient. The pump burns one ATP for every cycle. This is active transport." Teaching point: moving against the
   gradient is the only kind that costs energy, and that is why cells need ATP all the time.

8. One rule. Camera: whole board (no camera list). Actions: pick ways [1, 2, 3, 4]; banner at membrane "Downhill is
   free. Uphill costs ATP." Teaching point: the whole lesson in one sentence.

### Notes for the writer of the board JSON

- Every step restates what it needs; effects do not carry over. Step 4 does not need the oxygen counts, so the oxygen
  clouds return to 12 and 2 when it plays; that is acceptable here because the camera has moved to the water row.
- `move` targets are the new top left of the particle box; the particles keep their size.
- `count` on a particles component is the existing count action; the particles view reacts to the same `CountTo`
  effect as a counter does.
- The membrane's picked channel is drawn open (gap glows); nothing else is needed to show the door.
