using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The note's own rules: it has to fit on a note. It may be empty, since a new note starts that way.
/// </summary>
public sealed class NoteSpecValidator : AbstractValidator<NoteSpec>
{
    /// <summary>Builds the note rules.</summary>
    public NoteSpecValidator()
    {
        RuleFor(note => note.Text)
            .MaximumLength(200).WithMessage("A note's text must be 200 characters or fewer.");
    }
}
