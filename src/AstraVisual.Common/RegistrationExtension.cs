using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Common;

/// <summary>
/// Registers the general pieces an app can put on a board: the components, the step actions, the effects they apply and
/// the answered event.
/// </summary>
public static class RegistrationExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the general components, step actions, effects and the answered event, after <c>AddAstraVisual</c>.</summary>
        public IServiceCollection AddCommonPieces()
        {
            // The effects the general step actions apply, beyond the library's Emphasize.
            services.AddEffect<Pulse>();
            services.AddEffect<Shake>();
            services.AddEffect<Appear>();
            services.AddEffect<Mark>();
            services.AddEffect<Glow>();
            services.AddEffect<CountTo>();
            services.AddEffect<FillTo>();
            services.AddEffect<Typewrite>();
            services.AddEffect<Pick>();
            services.AddEffect<Hidden>();
            services.AddEffect<MoveTo>();

            // The events the general pieces raise, beyond the library's next, entered, clicked and done.
            services.AddEvent<Answered, AnsweredMatch>("answered", CommonJson.Default.AnsweredMatch,
                validator: new AnsweredMatchValidator(), descriptor: new AnsweredDescriptor());

            // Boxes with words in them.
            services.AddComponent<CardSpec, CardView>("card", CommonJson.Default.CardSpec, CardSpec.DefaultSize, new CardSpecValidator(), descriptor: new CardSpecDescriptor());
            services.AddComponent<NoteSpec, NoteView>("note", CommonJson.Default.NoteSpec, NoteSpec.DefaultSize, new NoteSpecValidator(), outline: Outline.None, descriptor: new NoteSpecDescriptor());
            services.AddComponent<TextSpec, TextView>("text", CommonJson.Default.TextSpec, TextSpec.DefaultSize, new TextSpecValidator(), outline: Outline.None, descriptor: new TextSpecDescriptor());
            services.AddComponent<CircleSpec, CircleView>("circle", CommonJson.Default.CircleSpec, CircleSpec.DefaultSize, new CircleSpecValidator(), outline: Outline.Ellipse, descriptor: new CircleSpecDescriptor());
            services.AddComponent<DiamondSpec, DiamondView>("diamond", CommonJson.Default.DiamondSpec, DiamondSpec.DefaultSize, new DiamondSpecValidator(), outline: Outline.Diamond, descriptor: new DiamondSpecDescriptor());
            services.AddComponent<TagSpec, TagView>("tag", CommonJson.Default.TagSpec, TagSpec.DefaultSize, new TagSpecValidator(), outline: Outline.None, descriptor: new TagSpecDescriptor());
            services.AddComponent<FrameSpec, FrameView>("frame", CommonJson.Default.FrameSpec, FrameSpec.DefaultSize, new FrameSpecValidator(), descriptor: new FrameSpecDescriptor());
            services.AddComponent<CalloutSpec, CalloutView>("callout", CommonJson.Default.CalloutSpec, CalloutSpec.DefaultSize, new CalloutSpecValidator(), outline: Outline.None, descriptor: new CalloutSpecDescriptor());

            // Pictures.
            services.AddComponent<PersonSpec, PersonView>("person", CommonJson.Default.PersonSpec, PersonSpec.DefaultSize, new PersonSpecValidator(), outline: Outline.None, descriptor: new PersonSpecDescriptor());
            services.AddComponent<DatabaseSpec, DatabaseView>("database", CommonJson.Default.DatabaseSpec, DatabaseSpec.DefaultSize, new DatabaseSpecValidator(), outline: Outline.None, descriptor: new DatabaseSpecDescriptor());
            services.AddComponent<IconSpec, IconView>("icon", CommonJson.Default.IconSpec, IconSpec.DefaultSize, new IconSpecValidator(), outline: Outline.None, descriptor: new IconSpecDescriptor());
            services.AddComponent<WindowSpec, WindowView>("window", CommonJson.Default.WindowSpec, WindowSpec.DefaultSize, new WindowSpecValidator(), outline: Outline.None, descriptor: new WindowSpecDescriptor());

            // Data with parts a state can pick out.
            services.AddComponent<CodeSpec, CodeView>("code", CommonJson.Default.CodeSpec, CodeSpec.DefaultSize, new CodeSpecValidator(), descriptor: new CodeSpecDescriptor());
            services.AddComponent<ListSpec, ListView>("list", CommonJson.Default.ListSpec, ListSpec.DefaultSize, new ListSpecValidator(), descriptor: new ListSpecDescriptor());
            services.AddComponent<TableSpec, TableView>("table", CommonJson.Default.TableSpec, TableSpec.DefaultSize, new TableSpecValidator(), descriptor: new TableSpecDescriptor());
            services.AddComponent<StackSpec, StackView>("stack", CommonJson.Default.StackSpec, StackSpec.DefaultSize, new StackSpecValidator(), outline: Outline.None, descriptor: new StackSpecDescriptor());
            services.AddComponent<ArraySpec, ArrayView>("array", CommonJson.Default.ArraySpec, ArraySpec.DefaultSize, new ArraySpecValidator(), outline: Outline.None, descriptor: new ArraySpecDescriptor());
            services.AddComponent<BarsSpec, BarsView>("bars", CommonJson.Default.BarsSpec, BarsSpec.DefaultSize, new BarsSpecValidator(), descriptor: new BarsSpecDescriptor());
            services.AddComponent<CounterSpec, CounterView>("counter", CommonJson.Default.CounterSpec, CounterSpec.DefaultSize, new CounterSpecValidator(), descriptor: new CounterSpecDescriptor());
            services.AddComponent<ProgressSpec, ProgressView>("progress", CommonJson.Default.ProgressSpec, ProgressSpec.DefaultSize, new ProgressSpecValidator(), outline: Outline.None, descriptor: new ProgressSpecDescriptor());

            // Lines and pen marks.
            services.AddComponent<ArrowSpec, ArrowView>("arrow", CommonJson.Default.ArrowSpec, ArrowSpec.LabelSize, line: new ArrowSpecLine(), descriptor: new ArrowSpecDescriptor());
            services.AddComponent<LineSpec, LineView>("line", CommonJson.Default.LineSpec, LineSpec.LabelSize, line: new LineSpecLine(), descriptor: new LineSpecDescriptor());
            services.AddComponent<LinkSpec, LinkView>("link", CommonJson.Default.LinkSpec, LinkSpec.LabelSize, line: new LinkSpecLine(), descriptor: new LinkSpecDescriptor());
            services.AddComponent("stroke", CommonJson.Default.StrokeSpec, stroke: new StrokeSpecStroke(), descriptor: new StrokeSpecDescriptor());

            // Step actions with a view beside a component.
            services.AddStepAction<PopupSpec, PopupView>("popup", CommonJson.Default.PopupSpec, PopupSpec.DefaultSize, new PopupSpecValidator(), place: new PopupSpecPlace(), descriptor: new PopupSpecDescriptor());
            services.AddStepAction<CaptionSpec, CaptionView>("caption", CommonJson.Default.CaptionSpec, CaptionSpec.DefaultSize, new CaptionSpecValidator(), place: new CaptionSpecPlace(), descriptor: new CaptionSpecDescriptor());
            services.AddStepAction<BannerSpec, BannerView>("banner", CommonJson.Default.BannerSpec, BannerSpec.DefaultSize, new BannerSpecValidator(), place: new BannerSpecPlace(), descriptor: new BannerSpecDescriptor());
            services.AddStepAction<PointSpec, PointView>("point", CommonJson.Default.PointSpec, PointSpec.DefaultSize, new PointSpecValidator(), place: new PointSpecPlace(), descriptor: new PointSpecDescriptor());
            services.AddStepAction<NumberSpec, NumberView>("number", CommonJson.Default.NumberSpec, NumberSpec.DefaultSize, new NumberSpecValidator(), place: new NumberSpecPlace(), descriptor: new NumberSpecDescriptor());

            // Step actions that ask the reader something and raise an event with the answer.
            services.AddStepAction<ChooseSpec, ChooseView>("choose", CommonJson.Default.ChooseSpec, ChooseSpec.DefaultSize, new ChooseSpecValidator(),
                place: new ChooseSpecPlace(), descriptor: new ChooseSpecDescriptor(), raises: [typeof(Answered)], reportsDone: true);

            // Step actions that apply an effect to components. Those whose animation plays once (shake, appear, mark)
            // report done when it ends, through Fx; the rest are done as soon as they start, since they last
            // or repeat while the state plays.
            services.AddStepAction("highlight", CommonJson.Default.HighlightSpec, new HighlightSpecValidator(), new HighlightSpecReferences(), new HighlightSpecEffects(), descriptor: new HighlightSpecDescriptor());
            services.AddStepAction("pulse", CommonJson.Default.PulseSpec, new ComponentsValidator<PulseSpec>(pulse => pulse.Components, "pulse"), new ComponentsReferences<PulseSpec>(pulse => pulse.Components, (pulse, ids) => pulse with { Components = ids }), new ComponentsEffect<PulseSpec>(pulse => pulse.Components, _ => new Pulse()), descriptor: new PulseSpecDescriptor());
            services.AddStepAction("shake", CommonJson.Default.ShakeSpec, new ComponentsValidator<ShakeSpec>(shake => shake.Components, "shake"), new ComponentsReferences<ShakeSpec>(shake => shake.Components, (shake, ids) => shake with { Components = ids }), new ComponentsEffect<ShakeSpec>(shake => shake.Components, _ => new Shake()), descriptor: new ShakeSpecDescriptor(), reportsDone: true);
            services.AddStepAction("appear", CommonJson.Default.AppearSpec, new ComponentsValidator<AppearSpec>(appear => appear.Components, "appear"), new ComponentsReferences<AppearSpec>(appear => appear.Components, (appear, ids) => appear with { Components = ids }), new ComponentsEffect<AppearSpec>(appear => appear.Components, _ => new Appear()), descriptor: new AppearSpecDescriptor(), reportsDone: true);
            services.AddStepAction("mark", CommonJson.Default.MarkSpec, new ComponentsValidator<MarkSpec>(mark => mark.Components, "mark"), new ComponentsReferences<MarkSpec>(mark => mark.Components, (mark, ids) => mark with { Components = ids }), new ComponentsEffect<MarkSpec>(mark => mark.Components, mark => new Mark(mark.Kind)), descriptor: new MarkSpecDescriptor(), reportsDone: true);
            services.AddStepAction("glow", CommonJson.Default.GlowSpec, new ComponentsValidator<GlowSpec>(glow => glow.Components, "glow"), new ComponentsReferences<GlowSpec>(glow => glow.Components, (glow, ids) => glow with { Components = ids }), new ComponentsEffect<GlowSpec>(glow => glow.Components, glow => new Glow(glow.Colour)), descriptor: new GlowSpecDescriptor());
            services.AddStepAction("colour", CommonJson.Default.ColourSpec, new ComponentsValidator<ColourSpec>(colour => colour.Components, "colour"), new ComponentsReferences<ColourSpec>(colour => colour.Components, (colour, ids) => colour with { Components = ids }), new ComponentsEffect<ColourSpec>(colour => colour.Components, colour => new Recolour(colour.Colour)), descriptor: new ColourSpecDescriptor());
            services.AddStepAction("type", CommonJson.Default.TypeSpec, new ComponentsValidator<TypeSpec>(type => type.Components, "type"), new ComponentsReferences<TypeSpec>(type => type.Components, (type, ids) => type with { Components = ids }), new ComponentsEffect<TypeSpec>(type => type.Components, _ => new Typewrite()), descriptor: new TypeSpecDescriptor());
            services.AddStepAction("count", CommonJson.Default.CountSpec, references: new ComponentReferences<CountSpec>(count => count.Component), effects: new ComponentEffect<CountSpec>(count => count.Component, count => new CountTo(count.Value)), descriptor: new CountSpecDescriptor());
            services.AddStepAction("fill", CommonJson.Default.FillSpec, new FillSpecValidator(), new ComponentReferences<FillSpec>(fill => fill.Component), new ComponentEffect<FillSpec>(fill => fill.Component, fill => new FillTo(fill.Value)), descriptor: new FillSpecDescriptor());
            services.AddStepAction("pick", CommonJson.Default.PickSpec, new PickSpecValidator(), new ComponentReferences<PickSpec>(pick => pick.Component), new ComponentEffect<PickSpec>(pick => pick.Component, pick => new Pick(pick.Positions)), descriptor: new PickSpecDescriptor());
            services.AddStepAction("hide", CommonJson.Default.HideSpec, new ComponentsValidator<HideSpec>(hide => hide.Components, "hide"), new ComponentsReferences<HideSpec>(hide => hide.Components, (hide, ids) => hide with { Components = ids }), new ComponentsEffect<HideSpec>(hide => hide.Components, _ => new Hidden()), descriptor: new HideSpecDescriptor());
            services.AddStepAction("move", CommonJson.Default.MoveSpec, new MoveSpecValidator(), new ComponentReferences<MoveSpec>(move => move.Component), new ComponentEffect<MoveSpec>(move => move.Component, move => new MoveTo(move.To, move.Via ?? [], move.Seconds ?? 1.6, move.Repeat)), descriptor: new MoveSpecDescriptor());

            return services;
        }
    }
}
