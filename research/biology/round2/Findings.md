# Biology round two: findings

The second biology lesson, why it was chosen, how it follows from the first, and the storyboard for its mockup page.
The pieces it asks for are in `Requests.md`; what still stands in the way is in `Limitations.md`.

## The concept: natural selection, told with the peppered moth

The lesson is stage 9 of the round one path (evolution by natural selection), with stage 8 (inheritance) as its
first act. It follows the peppered moth (Biston betularia) around Manchester: a pale, speckled moth with a rare dark
form, controlled by one gene in which the dark version is dominant. Coal smoke killed the pale lichen and blackened the
bark, birds found the pale moths more easily, and over some fifty generations the dark form went from a rarity in 1848
to the great majority by the end of the century. After the clean air laws of the 1950s the bark paled again and the
pale form came back.

Why this concept and not another:

- It uses the pieces round one left on the shelf. `population` and `shift` were not used at all in the membrane
  lesson; here they carry the whole second half. The `punnett` square was filled to three cells and then four as a
  coda; here it is the engine of the first act. The shared `move` gets a new job (a predator, not a molecule) and
  `count` drives a generation counter.
- It is one idea with a clear mechanism that a board can show rather than assert: variation, inheritance, uneven
  survival, many generations. Each of the four has a picture, and the lesson can tick them off a list as it goes, the
  way the membrane lesson ticked off its four ways across.
- It has the misconception every teacher of evolution fights: "the moths turned black to hide". The board can answer
  it directly by showing that no individual changes colour; particular individuals die and the survivors' alleles make
  the next generation.
- It has a twist that only inheritance explains: the pale allele never vanished, because it hid in dark carriers.
  That ties the two acts together and pays off the Punnett square.

What it does not use, and why. `cell`, `crowd`, `membrane`, `dna` and `unzip` stay out. DNA to protein (dna codons,
unzip, a ribosome moved along the mRNA) and cell division (the cell's phases as a filmstrip) were the other candidates;
both are good third lessons, but each uses fewer of the unused pieces than this one, and neither touches `population`
or `shift`. A forced dna on this board would have taught something slightly wrong: the real dark allele is a large
insertion of extra DNA into the gene cortex, not a single letter change the dna component could show.

## How round one's lesson leads into it

The membrane lesson ended on one family: a broken gene for the CFTR channel, two carrier parents (Ff and Ff), and a
Punnett square in which one child in four is ff. The learner has met alleles, dominance and the 3 to 1 square.

This lesson starts from that same square and asks the next question: what happens to an allele across a whole
population, over many generations, when the world around it changes? Steps 2 and 3 replay the Ff by Ff square as
Cc by Cc, so the learner recognises it, and then the board widens from one family to forty moths. The closing twist
(the pale allele hidden in Cc carriers) is the same fact as round one's healthy carriers of cystic fibrosis, seen at
the scale of a population.

## Round one pieces reused

| Piece | Round one use | Use here |
| --- | --- | --- |
| population | not used | the forty moths on their bark, and a second population coloured by genotype |
| shift | not used | each new generation |
| punnett | three cells, then four, as a coda | the Cc by Cc cross filled in two steps, with the recessive cell in the pale moths' colour (a change, see `Requests.md`) |
| move (shared) | molecules through the membrane | a bird swooping over the moths on repeat |
| count (shared) | crowds and the ATP counter | the generation counter |

Existing general pieces: `text`, `sticker`, `counter`, `list`, `pick`, `highlight`, `appear`, `popup`, `caption`,
`banner`.

New pieces (see `Requests.md`): `cull` (step action), `tone` (step action), `trend` (component). Changes to
`population` (a ground with a tone, a carrier core colour per trait, reacting to `Cull` and `ToneTo`, continuing from
the last shown mix) and to `punnett` (a recessive colour).

## The storyboard

### The board

Canvas 1300 by 750. Four zones: the moths on the left (the phenomenon), a free lane in the middle for the teacher's
words and the bird, the genetics top right (the Punnett square and the running list), and the long view bottom right
(the trend). The second population, coloured by genotype, sits under the moths so the two can be framed together.

| Id | Type | At | Size | Fields |
| --- | --- | --- | --- | --- |
| title | text | 40, 20 | 760 x 50 | text "Why the peppered moth turned black", scale large, align left |
| moths | population | 40, 90 | 400 x 290 | traits [ { name "pale", colour yellow }, { name "dark", colour ink } ], counts [36, 4], label "one wood, 40 moths", ground bark, tone 15 |
| bird | sticker | 490, 100 | 80 x 80 | a bird emoji, written as the escape "\ud83d\udc26" in the JSON |
| gen | counter | 500, 610 | 160 x 100 | value 1, label "generation", colour gray |
| cross | punnett | 740, 100 | 280 x 280 | top ["C", "c"], side ["C", "c"], topLabel "dark moth Cc", sideLabel "dark moth Cc", colour ink, recessive yellow |
| ways | list | 1060, 100 | 200 x 220 | title "Selection needs", items ["Variation", "Inheritance", "Uneven survival", "Many generations"], numbered true, colour teal |
| genes | population | 40, 470 | 400 x 240 | traits [ { name "dark CC", colour ink }, { name "dark Cc", colour ink, inner yellow }, { name "pale cc", colour yellow } ], counts [19, 17, 4], label "the same 40, by genes" |
| share | trend | 740, 440 | 520 x 270 | title "dark moths in the model wood", labels "1" to "10", values [10, 15, 30, 55, 80, 90, 90, 75, 55, 35], max 100, unit "%", events [ { at 7, text "clean air" } ], colour violet |

Right and bottom edges of each box: title 800, 70; moths 440, 380; bird 570, 180; gen 660, 710; cross 1020, 380; ways
1260, 320; genes 440, 710; share 1260, 710. No two boxes overlap, every box is at least 30 units from its neighbours
and 40 from the canvas edge, and every step has a title and a camera, so `lint_board` should give no warnings.

Reserved places for views. They are not boxes, so the linter cannot see them (see `Limitations.md`):

- Lane A, top left corner (470, 200): popups about the moths, up to 240 by 100, so x 470 to 710 and y 200 to 300,
  clear of the bird above and of the Punnett square at x 740.
- Lane B, top left corner (470, 470): the popup about the genes population, clear of the counter at y 610.
- Banner place (40, 390): the strip between the two populations, 90 units high, for the two one line banners.
- A caption under the Punnett square lands between y 380 and the trend at y 440.

Numbers. The model wood has forty moths so every dot reads; the trend's ten points are model generations, not years,
and the real change near Manchester took about fifty. The genotype population follows from generation 6 by the
Hardy-Weinberg proportions: 4 pale in 40 gives a pale allele share of about 0.32, so about 19 CC, 17 Cc and 4 cc. The
cull in step 5 (18 of 36 pale, 1 of 4 dark) leaves 18 pale and 3 dark, and the next generation of 6 dark in 40 is
about what the survivors' alleles give.

### The steps

1. One species, two looks. Camera: title, moths, ways. Actions: highlight [moths]; pick ways [1]; popup at
   (470, 200) "Peppered moths, England, 1840s. Most are pale and speckled, a few almost black. One species, two
   looks." Teaching point: variation is there before anything selects; selection has nothing to work on without it.

2. Dark is one gene. Camera: cross, ways. Actions: pick cross [1, 2, 3]; pick ways [2]; caption at cross "C makes a
   dark moth, c a pale one. One C is enough, so CC and Cc moths both look dark." Teaching point: dominance, with the
   square the learner already knows from the cystic fibrosis step; the dark cells fill in ink.

3. Pale hides inside dark. Camera: cross. Actions: pick cross [1, 2, 3, 4]; caption at cross "Two dark Cc parents, one
   pale cc child in four. The c allele rides along unseen in dark carriers." Teaching point: the look of a moth does
   not tell you its alleles; this is the fact the last act turns on. The fourth cell fills in the pale moths' yellow.

4. The trees go black. Camera: moths, gen. Actions: tone moths 85; count gen 1; popup at (470, 200) "Coal smoke kills
   the pale lichen and blackens the bark. The moths did not change; their background did." Teaching point: the
   environment changed first; the dark dots vanish into the bark and the pale ones stand out.

5. The birds choose. Camera: moths, bird, ways. Actions: tone moths 85; move bird to (300, 200) via [(380, 120)],
   seconds 2, repeat; cull moths [18, 1]; pick ways [3]; popup at (470, 200) "Birds hunt by sight. On black bark they
   find half the pale moths before they lay eggs, and one dark one." Teaching point: selection is particular
   individuals dying before they breed, not a population deciding anything. The eaten moths become empty rings.

6. The survivors breed. Camera: moths, gen, share. Actions: tone moths 85; shift moths [34, 6]; count gen 2; pick share
   [1, 2]; popup at (470, 200) "Only the survivors breed, so their alleles make the next 40: now 6 dark instead of 4."
   Teaching point: inheritance carries the survival difference into the next generation; the gaps fill with new
   moths, a few more of them dark.

7. Generation after generation. Camera: moths, gen, share, ways. Actions: tone moths 85; shift moths [4, 36]; count gen
   6; pick share [1, 2, 3, 4, 5, 6]; pick ways [4]; popup at (470, 200) "Repeat each year. Near Manchester the dark
   form went from a rarity in 1848 to about 98 in 100 by 1895." Teaching point: a small edge, compounded over
   generations, turns a population over; the trend draws the S shape.

8. No moth changed. Camera: moths, ways. Actions: tone moths 85; shift moths [4, 36]; pick ways [1, 2, 3, 4]; banner at
   (40, 390) "No moth turned black. Birds chose who bred." Teaching point: the misconception named and answered; the
   individuals never changed, the mix did.

9. What the birds cannot see. Camera: moths, genes. Actions: tone moths 85; shift moths [4, 36]; appear [genes];
   highlight [genes]; popup at (470, 470) "The same 40 by genes. 17 of the 36 dark moths are Cc: they still carry the
   pale allele, out of the birds' sight." Teaching point: genotype is not phenotype; selection only sees the look, so
   a recessive allele survives in carriers. The Cc dots are ink with a yellow core.

10. Clean air. Camera: moths, gen, share. Actions: tone moths 15; shift moths [26, 14]; count gen 10; pick share [1, 2,
    3, 4, 5, 6, 7, 8, 9, 10]; popup at (470, 200) "Clean air came back after 1956 and the bark paled. The pale allele
    was waiting in carriers; no new mutation needed." Teaching point: selection runs both ways and works on what is
    already there; the clean air mark shows on the trend at generation 7.

11. One rule. Camera: moths, cross, share, ways. Actions: tone moths 15; shift moths [26, 14]; pick ways [1, 2, 3, 4];
    banner at (40, 390) "Variation, inheritance, uneven survival, time." Teaching point: natural selection in one
    line, with each word pointing at a part of the board the learner has seen work.

Every popup is under the 120 character limit and both banners under 60.

### Notes for the writer of the board JSON

- Steps 5 to 9 restate `tone moths 85` and steps 6 on restate the shift, because effects end with their step. Step 11
  restates the last state so the summary does not show generation 1. See limitation 1 in `Limitations.md`.
- The generation is a counter, not the population's label, because a step cannot change a field such as the label.
- `genes` is on the board from step 1, faded by the camera until step 9. A board that wants it absent until then must
  `hide` it on every earlier step. See limitation 5.
- The bird's move ends on top of the moths on purpose; the linter does not look at move paths, so it will not warn.
- The popups and banners use places, not anchors on components, because a popup to the right of the moths would land
  on the bird and the counter, and a banner above them would land on the title.
- `pick` on `cross` and `share` and `count` on `gen` work with the registry as it is (the punnett and the counter
  already react, the trend will); the pick descriptor in the guide does not say so for the punnett. See limitation 4.
