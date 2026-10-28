using System.Linq.Expressions;
using FluentValidation;

namespace AstraVisual.Sample;

/// <summary>
/// The rules of a step action that has to name at least one component, built from the field that names them so each
/// such action doesn't need its own class.
/// </summary>
/// <typeparam name="TSpec">The step action.</typeparam>
public sealed class ComponentsValidator<TSpec> : AbstractValidator<TSpec>
{
    /// <summary>Requires at least one id in <paramref name="field"/>, naming the action <paramref name="name"/> in the message.</summary>
    public ComponentsValidator(Expression<Func<TSpec, IReadOnlyList<string>>> field, string name)
    {
        RuleFor(field)
            .NotEmpty().WithMessage($"A {name} needs at least one component.");
    }
}
