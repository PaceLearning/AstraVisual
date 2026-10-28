namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a population is for and what its fields mean.
/// </summary>
public sealed class PopulationSpecDescriptor : SpecDescriptor<PopulationSpec>
{
    /// <summary>Describes the population and gives an example.</summary>
    public PopulationSpecDescriptor()
    {
        Describe("A population of individuals as a grid of dots, ten wide, each in its trait's colour, with a legend of the traits under it and a label under that. Default size 240 by 220; give 400 by 290 for forty on a ground. With a ground (bark, sand, grass, water) the dots sit scattered on a patch of it filling the grid area and grow up to 12 units across in radius, for camouflage: a tone action darkens or lightens the ground. A state can shift it to new counts per trait: the dots recolour in place over about a second, so the learner sees individuals turn over. A state can cull it: some individuals of each trait die and leave empty rings, and the legend reads the survivors. A strike crosses the whole of it out.");
        Field(population => population.Traits, "The kinds of individual, from 2 to 4, each { \"name\": at most 16 characters, \"colour\": a palette name, \"inner\": an optional palette name for a smaller core in each dot }. Use inner for a carrier, such as a dark Cc moth with an ink dot and a yellow core: it looks like the dark trait but carries the pale one.");
        Field(population => population.Counts, "How many of each trait at the start, one per trait in order, each 0 or more, adding up to 1 to 100.");
        Field(population => population.Label, "A name under the grid, such as one wood, 40 moths. At most 40 characters.");
        Field(population => population.Mixed, "true (the default) intersperses individuals of different traits, fixed by the id so the same board always looks the same; false blocks each trait together.");
        Field(population => population.Ground, "What the dots sit on: none (the default), bark (gray brown with fissures and pale lichen), sand (speckled), grass (short strokes) or water (wavy lines).");
        Field(population => population.Tone, "How dark the ground is, from 0 the palest to 100 the darkest; 20 when left out. Only drawn with a ground; a tone action changes it for one state.");
        Example(new PopulationSpec { Id = "moths", At = new Point(40, 90), Size = new Size(400, 290), Traits = [new PopulationTrait { Name = "pale", Colour = Palette.Yellow }, new PopulationTrait { Name = "dark", Colour = Palette.Ink }], Counts = [36, 4], Label = "one wood, 40 moths", Ground = PopulationGround.Bark, Tone = 15 });
    }
}
