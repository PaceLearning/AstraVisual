namespace AstraVisual.Common;

/// <summary>
/// Tells the AI when answered is raised and what a handler can match.
/// </summary>
public sealed class AnsweredDescriptor : EventDescriptor<Answered, AnsweredMatch>
{
    /// <summary>Describes the event and its match.</summary>
    public AnsweredDescriptor()
    {
        Describe("Raised when the reader answers a question, such as a choose. Its source is the question's id.");
        Field(match => match.Is, "Only this answer, written exactly as the option, such as \"Ask the database\".");
        Field(match => match.IsNot, "Any answer but this one.");
        Example(new AnsweredMatch { Is = "Ask the database" });
    }
}
