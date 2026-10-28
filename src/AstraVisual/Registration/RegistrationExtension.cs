using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AstraVisual;

/// <summary>
/// Registers the components, step actions, effects and events an app can put on a board.
/// </summary>
public static class RegistrationExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the catalogs and readers every board needs, whatever pieces the app adds, the effects the library
        /// ships: <see cref="Emphasize"/>, <see cref="Hidden"/> and <see cref="MoveTo"/>, which the board carries out on any
        /// component, and <see cref="Flowing"/>, <see cref="Dashed"/> and <see cref="Retarget"/>, which the canvas carries
        /// out on any line, and the events the board raises itself: <see cref="Next"/> as <c>"next"</c>,
        /// <see cref="Entered"/> as <c>"entered"</c>, <see cref="Clicked"/> as <c>"clicked"</c> and <see cref="Done"/> as
        /// <c>"done"</c>.
        /// </summary>
        public IServiceCollection AddAstraVisual()
        {
            services.TryAddSingleton<ComponentCatalog>();
            services.TryAddSingleton<StepActionCatalog>();
            services.TryAddSingleton<EffectCatalog>();
            services.TryAddSingleton<EventCatalog>();
            services.TryAddSingleton<StateReader>();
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
            services.AddEffect<Recolour>();
            // The built in events are added once, however many times the app calls this.
            services.TryAddEnumerable(ServiceDescriptor.Singleton<EventRegistration>(new EventRegistration<Next> { Name = "next", Descriptor = new BuiltInEventDescriptor<Next>("Raised when the reader presses Next, or when the state's hold runs out. It has no source, so a handler for it gives no from. When no handler for it has a go, the board goes on to the following state.") }));
            services.TryAddEnumerable(ServiceDescriptor.Singleton<EventRegistration>(new EventRegistration<Entered> { Name = "entered", Descriptor = new BuiltInEventDescriptor<Entered>("Raised when a state is entered, for the state itself and for each parent entered with it. Its source is the state's id.") }));
            services.TryAddEnumerable(ServiceDescriptor.Singleton<EventRegistration>(new EventRegistration<Clicked> { Name = "clicked", Descriptor = new BuiltInEventDescriptor<Clicked>("Raised when the reader clicks a component or a part of one, but only while a handler in the current state, a parent of it or the board listens for clicked; anywhere else a click selects. Its source is the component's id, or its id, a # and the part, such as \"cell#nucleus\".") }));
            services.TryAddEnumerable(ServiceDescriptor.Singleton<EventRegistration>(new EventRegistration<Done> { Name = "done", Descriptor = new BuiltInEventDescriptor<Done>("Raised when an action finishes: an effect that plays once when it ends, one that arrives somewhere when it arrives, a lasting effect or a view as soon as it shows, and a question when it is answered. Its source is the action's id, so give the action an id to listen to it.") }));

            return services;
        }

        /// <summary>
        /// Registers an event with a match, found in a handler's JSON by <paramref name="name"/>, whose <c>match</c> is read
        /// into <typeparamref name="TMatch"/> with <paramref name="json"/> and, when given, checked with
        /// <paramref name="validator"/>. The match's own <see cref="IEventMatch{TEvent}.Fits"/> says whether a raised event
        /// fits it, so the library never looks at its fields. What the AI reads about it comes from
        /// <paramref name="descriptor"/> when given.
        /// </summary>
        /// <typeparam name="TEvent">The record of the event.</typeparam>
        /// <typeparam name="TMatch">The record a handler's match is read into.</typeparam>
        public IServiceCollection AddEvent<TEvent, TMatch>(string name, JsonTypeInfo<TMatch> json, IValidator<TMatch>? validator = null, EventDescriptor<TEvent, TMatch>? descriptor = null) where TEvent : BoardEvent where TMatch : IEventMatch<TEvent>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.AddSingleton<EventRegistration>(new EventRegistration<TEvent, TMatch> { Name = name, Json = json, Validator = validator, Descriptor = descriptor });

            return services;
        }

        /// <summary>
        /// Registers an event without a match, found in a handler's JSON by <paramref name="name"/>, so a handler for it
        /// hears every one from its <c>from</c>. What the AI reads about it comes from <paramref name="descriptor"/> when
        /// given.
        /// </summary>
        /// <typeparam name="TEvent">The record of the event.</typeparam>
        public IServiceCollection AddEvent<TEvent>(string name, EventDescriptor<TEvent>? descriptor = null) where TEvent : BoardEvent
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            services.AddSingleton<EventRegistration>(new EventRegistration<TEvent> { Name = name, Descriptor = descriptor });

            return services;
        }

        /// <summary>
        /// Registers a type of effect, so step actions can apply it and component views can react to it. With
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
        /// <see cref="ComponentRegistration{TSpec}.OutlinePath"/>. With <paramref name="raises"/>, the event records the
        /// view raises, such as <c>[typeof(Answered)]</c>, the guide lists them under the component and a handler can listen
        /// to it for them. With <paramref name="reportsDone"/>, the view tells the board when an effect it plays has
        /// finished, so <c>done</c> waits for it.
        /// </summary>
        /// <typeparam name="TSpec">The record the component's JSON is read into.</typeparam>
        /// <typeparam name="TView">The Razor view that draws the component's words.</typeparam>
        public IServiceCollection AddComponent<TSpec, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView>(string name, JsonTypeInfo<TSpec> json, Size defaultSize, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, Outline outline = Outline.Rectangle, SpecLine<TSpec>? line = null, SpecDescriptor<TSpec>? descriptor = null, Func<TSpec, IReadOnlyList<string>>? parts = null, Func<TSpec, string>? outlinePath = null, IReadOnlyList<Type>? raises = null, bool reportsDone = false) where TSpec : ComponentSpec where TView : ComponentView<TSpec>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);
            ArgumentNullException.ThrowIfNull(defaultSize);

            if (raises?.FirstOrDefault(raised => !raised.IsSubclassOf(typeof(BoardEvent))) is { } wrong)
                throw new ArgumentException($"{wrong.Name} isn't an event. A component raises records deriving from BoardEvent.", nameof(raises));

            services.AddSingleton<ComponentRegistration>(new ComponentRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, View = typeof(TView), DefaultSize = defaultSize, Outline = outline, Line = line, Descriptor = descriptor, Parts = parts, OutlinePath = outlinePath, Raises = raises ?? [], ReportsDone = reportsDone });

            return services;
        }

        /// <summary>
        /// Registers a type of step action, found in JSON by <paramref name="name"/>, read with <paramref name="json"/>
        /// and, when given, checked with <paramref name="validator"/> and with <paramref name="references"/> saying which
        /// fields hold component ids, applying the effects <paramref name="effects"/> says while its state plays.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given. With
        /// <paramref name="reportsDone"/>, the views of the components it lands on tell the board when its effects have
        /// finished, so <c>done</c> waits for them; without it, <c>done</c> is raised as soon as the action starts.
        /// </summary>
        /// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
        public IServiceCollection AddStepAction<TSpec>(string name, JsonTypeInfo<TSpec> json, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, StepEffects<TSpec>? effects = null, SpecDescriptor<TSpec>? descriptor = null, bool reportsDone = false) where TSpec : StepActionSpec
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);

            services.AddSingleton<StepActionRegistration>(new StepActionRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, Effects = effects, Descriptor = descriptor, ReportsDone = reportsDone });

            return services;
        }

        /// <summary>
        /// Registers a type of step action that is drawn by <typeparamref name="TView"/> while its state plays, in a box
        /// that fits its content up to <paramref name="defaultSize"/>, placed where <paramref name="place"/> says, found in
        /// JSON by <paramref name="name"/>, read with <paramref name="json"/> and, when given, checked with
        /// <paramref name="validator"/> and <paramref name="references"/>, applying the effects <paramref name="effects"/>
        /// says.
        /// What the AI reads about it comes from <paramref name="descriptor"/> when given. With <paramref name="raises"/>,
        /// the event records the view raises, such as <c>[typeof(Answered)]</c>, the guide lists them under the action and a
        /// handler can listen to it for them. With <paramref name="reportsDone"/>, the view tells the board when it has
        /// finished, such as when its question is answered, so <c>done</c> waits for it; without it, <c>done</c> is raised
        /// as soon as the action starts.
        /// </summary>
        /// <typeparam name="TSpec">The record the action's JSON is read into.</typeparam>
        /// <typeparam name="TView">The Razor view that draws the action.</typeparam>
        public IServiceCollection AddStepAction<TSpec, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView>(string name, JsonTypeInfo<TSpec> json, Size defaultSize, IValidator<TSpec>? validator = null, SpecReferences<TSpec>? references = null, StepEffects<TSpec>? effects = null, SpecPlace<TSpec>? place = null, SpecDescriptor<TSpec>? descriptor = null, IReadOnlyList<Type>? raises = null, bool reportsDone = false) where TSpec : StepActionSpec where TView : StepActionView<TSpec>
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            ArgumentNullException.ThrowIfNull(json);
            ArgumentNullException.ThrowIfNull(defaultSize);

            if (raises?.FirstOrDefault(raised => !raised.IsSubclassOf(typeof(BoardEvent))) is { } wrong)
                throw new ArgumentException($"{wrong.Name} isn't an event. A step action raises records deriving from BoardEvent.", nameof(raises));

            services.AddSingleton<StepActionRegistration>(new StepActionRegistration<TSpec> { Name = name, Json = json, Validator = validator, References = references, Effects = effects, Place = place, View = typeof(TView), DefaultSize = defaultSize, Descriptor = descriptor, Raises = raises ?? [], ReportsDone = reportsDone });

            return services;
        }
    }
}
