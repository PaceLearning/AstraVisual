namespace AstraVisual.Sample;

/// <summary>
/// Tells the AI what a person is for and what its fields mean.
/// </summary>
public sealed class PersonSpecDescriptor : SpecDescriptor<PersonSpec>
{
    /// <summary>Describes the person and gives an example.</summary>
    public PersonSpecDescriptor()
    {
        Describe("A stick figure with a name under it, for someone in the story: a user, a customer, an admin. Drawn in its colour. Default size 120 by 160.");
        Field(person => person.Name, "The person's name, such as Ana. At most 30 characters.");
        Field(person => person.Role, "What they are in the story, such as customer. At most 40 characters.");
        Example(new PersonSpec { Id = "ana", At = new Point(40, 200), Name = "Ana", Role = "customer", Colour = Palette.Pink });
    }
}
