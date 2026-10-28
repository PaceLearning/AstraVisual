namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what an atom is for and what its fields mean.
/// </summary>
public sealed class AtomSpecDescriptor : SpecDescriptor<AtomSpec>
{
    /// <summary>Describes the atom and gives an example.</summary>
    public AtomSpecDescriptor()
    {
        Describe("The Bohr picture of one atom: a nucleus in its colour with its proton and neutron counts, and electrons as dots on rings filled from the inside with 2, 8, 8, 2, so it covers the first twenty elements. The symbol sits at the top left and a charge badge appears at the top right when electrons differ from protons (red for positive, blue for negative). Default size 220 by 220, round. A state can pick shells by position, 1 nearest the nucleus, and can count its electrons to another number: leaving electrons slide out and fade, arriving ones slide in, and the badge updates when they land. The atom keeps the counted number until another count arrives, even after that state ends. A state can also transfer electrons to or from it (the transfer action): the given electrons slide off toward the other atom and fade, the taken ones slide in onto the outer shell drawn with the other mark (a cross among dots, a dot among crosses), and both badges change once they land; the atom keeps the result until a count or another transfer arrives, and a count clears the other marks.");
        Field(atom => atom.Element, "The element symbol, such as Na.");
        Field(atom => atom.Protons, "How many protons, from 1 to 20.");
        Field(atom => atom.Neutrons, "How many neutrons, from 0 to 30; left out, the nucleus shows protons only.");
        Field(atom => atom.Electrons, "How many electrons, from 0 to 20; left out, as many as protons, a neutral atom.");
        Field(atom => atom.Cross, "true to draw the electrons as small crosses in the atom's colour instead of dots, so after a transfer the learner sees whose electron is whose; false when left out.");
        Field(atom => atom.Label, "A name under the drawing, such as sodium. At most 40 characters.");
        Example(new AtomSpec { Id = "sodium", At = new Point(120, 160), Element = "Na", Protons = 11, Neutrons = 12, Label = "sodium", Cross = true, Colour = Palette.Violet });
    }
}
