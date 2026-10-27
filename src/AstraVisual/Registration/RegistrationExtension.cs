using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AstraVisual;

/// <summary>
/// Registers the components, step actions and effects an app can put on a board.
/// </summary>
public static class RegistrationExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the catalogs and readers every board needs, whatever pieces the app adds, and the effects the
        /// library ships: <see cref="Emphasize"/>, <see cref="Hidden"/> and <see cref="MoveTo"/>, which the board
        /// carries out on any component, and <see cref="Flowing"/>, <see cref="Dashed"/> and <see cref="Retarget"/>, which
        /// the canvas carries out on any line.
        /// </summary>
        public IServiceCollection AddAstraVisual()
        {
            services.TryAddSingleton<ComponentCatalog>();
            services.TryAddSingleton<StepActionCatalog>();
            services.TryAddSingleton<EffectCatalog>();
            services.TryAddSingleton<StepReader>();
            services.TryAddSingleton<BoardReader>();
            services.TryAddSingleton<BoardWriter>();
            services.TryAddSingleton<BoardGuide>();
            services.TryAddSingleton<BoardOutline>();
            services.TryAddSingleton<BoardGeometry>();
            services.TryAddSingleton<BoardLinter>();
            services.TryAddSingleton<BoardValidator>();
            services.TryAddSingleton<BoardChecker>();
            services.TryAddSingleton<BoardDeleter>();
            services.TryAddSingleton<BoardCopier>();
            services.AddEffect<Emphasize>();
            services.AddEffect<Hidden>();
            services.AddEffect<MoveTo>();
            services.AddEffect<Flowing>();
            services.AddEffect<Dashed>();
            services.AddEffect<Retarget>();

            return services;
        }

        /// <summary>
        /// Registers a type of effect, so steps can apply it and component views can react to it. With
        /// <paramref name="check"/>, which sees the effect and the component it lands on and gives back what is wrong,
        /// written as a fix, or null when nothing is, the board check refuses the effect where it can't work, such as
        /// <c>(count, target) =&gt; count.Value &gt; 999 ? "A counter shows up to 999. Count to 999 or less." : null</c>.
        /// Registering an effect again with a check adds the check to it.
        /// </summary>
        /// <typeparam name="TEffect">The record of the effect.</typeparam>
        public IServiceCollection AddEffect<TEffect>(Func<TEffect, EffectTarget, string?>? check = null) where TEffect : Effect
        {
            if (check is null)
                services.TryAddEnumerable(ServiceDescriptor.Singleton<EffectRegistration, EffectRegistration<TEffect>>());

            if (check is not null)
                services.AddSingleton<EffectRegistration>(new EffectRegistration<TEffect> { Checker = check });

            return services;
        }

        /// <summary>
        /// Registers a type of component, found in JSON by <paramref name="name"/>, read with <paramref name="json"/>
        /// and, when given, checked with <paramref name="validator"/> and with <paramref name="references"/> saying which
        /// fields hold component ids, and drawn as a line when <paramref name="line"/> is given, or as a freehand stroke
        /// when <paramref name="stroke"/> is.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given.
        /// </summary>
        /// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
        public IServiceCollection AddComponent<TSpec>(string name, JsonTypeInfo<TSpec> json, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, SpecLine<TSpec>? line = null, SpecStroke<TSpec>? stroke = null, SpecDescriptor<TSpec>? descriptor = null) where TSpec : ComponentSpec
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.AddSingleton<ComponentRegistration>(new ComponentRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, Line = line, Stroke = stroke, Descriptor = descriptor });

            return services;
        }

        /// <summary>
        /// Registers a type of component that is drawn on the board by <typeparamref name="TView"/> over a hand drawn
        /// <paramref name="outline"/>, at <paramref name="defaultSize"/> when it gives no size, found in JSON by
        /// <paramref name="name"/>, read with <paramref name="json"/> and, when given, checked with
        /// <paramref name="validator"/> and with <paramref name="references"/> saying which fields hold component ids. With
        /// <paramref name="line"/> it is drawn as a line instead, with the view as its label in the middle.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given. With <paramref name="parts"/>,
        /// which gives the names of a component's parts from its spec in order, such as
        /// <c>code =&gt; [.. code.Lines.Select((_, i) =&gt; $"line {i + 1}")]</c>, the board check refuses part anchors such as
        /// <c>"search#9"</c> to parts it doesn't have, and the guide lists them. The view marks each part in its markup
        /// with a <c>data-part</c> attribute holding the part's position counting from 1 or its name, so the board can
        /// measure where it is. With <paramref name="outlinePath"/> and an <paramref name="outline"/> of
        /// <see cref="Outline.Path"/>, the board sketches the SVG path it gives from the spec as the outline, written in a
        /// square 100 units wide and 100 tall stretched to the component's size; see
        /// <see cref="ComponentRegistration{TSpec}.OutlinePath"/>.
        /// </summary>
        /// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
        /// <typeparam name="TView">The Razor view that draws the component's words.</typeparam>
        public IServiceCollection AddComponent<TSpec, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView>(string name, JsonTypeInfo<TSpec> json, Size defaultSize, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, Outline outline = Outline.Rectangle, SpecLine<TSpec>? line = null, SpecDescriptor<TSpec>? descriptor = null, Func<TSpec, IReadOnlyList<string>>? parts = null, Func<TSpec, string>? outlinePath = null) where TSpec : ComponentSpec where TView : ComponentView<TSpec>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);
            ArgumentNullException.ThrowIfNull(defaultSize);

            services.AddSingleton<ComponentRegistration>(new ComponentRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, View = typeof(TView), DefaultSize = defaultSize, Outline = outline, Line = line, Descriptor = descriptor, Parts = parts, OutlinePath = outlinePath });

            return services;
        }

        /// <summary>
        /// Registers a type of step action, found in JSON by <paramref name="name"/>, read with <paramref name="json"/>
        /// and, when given, checked with <paramref name="validator"/> and with <paramref name="references"/> saying which
        /// fields hold component ids, applying the effects <paramref name="effects"/> says while its step plays.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given.
        /// </summary>
        /// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
        public IServiceCollection AddStepAction<TSpec>(string name, JsonTypeInfo<TSpec> json, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, StepEffects<TSpec>? effects = null, SpecDescriptor<TSpec>? descriptor = null) where TSpec : StepActionSpec
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.AddSingleton<StepActionRegistration>(new StepActionRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, Effects = effects, Descriptor = descriptor });

            return services;
        }

        /// <summary>
        /// Registers a type of step action that is drawn by <typeparamref name="TView"/> while its step plays, in a box that
        /// fits its content up to <paramref name="defaultSize"/>, placed where <paramref name="place"/> says, found in JSON by
        /// <paramref name="name"/>, read with <paramref name="json"/> and, when given, checked with
        /// <paramref name="validator"/> and <paramref name="references"/>, applying the effects <paramref name="effects"/>
        /// says.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given.
        /// </summary>
        /// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
        /// <typeparam name="TView">The Razor view that draws the action.</typeparam>
        public IServiceCollection AddStepAction<TSpec, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView>(string name, JsonTypeInfo<TSpec> json, Size defaultSize, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, StepEffects<TSpec>? effects = null, SpecPlace<TSpec>? place = null, SpecDescriptor<TSpec>? descriptor = null) where TSpec : StepActionSpec where TView : StepActionView<TSpec>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);
            ArgumentNullException.ThrowIfNull(defaultSize);

            services.AddSingleton<StepActionRegistration>(new StepActionRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, Effects = effects, Place = place, View = typeof(TView), DefaultSize = defaultSize, Descriptor = descriptor });

            return services;
        }
    }
}
