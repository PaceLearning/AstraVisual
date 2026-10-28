using Microsoft.Extensions.DependencyInjection;

namespace AstraVisual.Sample;

/// <summary>
/// Registers every piece the sample puts on a board: its components, its step actions, the effects they apply and the
/// events they raise.
/// </summary>
public static class SampleSpecs
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the sample's components, step actions, effects and events, after <c>AddAstraVisual</c>.</summary>
        public IServiceCollection AddSampleSpecs()
        {
            // The effects the sample's step actions apply, beyond the library's Emphasize.
            services.AddEffect<Pulse>();
            services.AddEffect<Shake>();
            services.AddEffect<Bounce>();
            services.AddEffect<Appear>();
            services.AddEffect<Spin>();
            services.AddEffect<Blink>();
            services.AddEffect<Strike>();
            services.AddEffect<Mark>();
            services.AddEffect<Glow>();
            services.AddEffect<CountTo>();
            services.AddEffect<FillTo>();
            services.AddEffect<Typewrite>();
            services.AddEffect<Pick>();
            services.AddEffect<Hidden>();
            services.AddEffect<MoveTo>();

            // The events the sample's pieces raise, beyond the library's next, entered, clicked and done.
            services.AddEvent<Answered, AnsweredMatch>("answered", SampleJson.Default.AnsweredMatch,
                validator: new AnsweredMatchValidator(), descriptor: new AnsweredDescriptor());

            // Boxes with words in them.
            services.AddComponent<CardSpec, CardView>("card", SampleJson.Default.CardSpec, CardSpec.DefaultSize, new CardSpecValidator(), descriptor: new CardSpecDescriptor());
            services.AddComponent<NoteSpec, NoteView>("note", SampleJson.Default.NoteSpec, NoteSpec.DefaultSize, new NoteSpecValidator(), outline: Outline.None, descriptor: new NoteSpecDescriptor());
            services.AddComponent<TextSpec, TextView>("text", SampleJson.Default.TextSpec, TextSpec.DefaultSize, new TextSpecValidator(), outline: Outline.None, descriptor: new TextSpecDescriptor());
            services.AddComponent<CircleSpec, CircleView>("circle", SampleJson.Default.CircleSpec, CircleSpec.DefaultSize, new CircleSpecValidator(), outline: Outline.Ellipse, descriptor: new CircleSpecDescriptor());
            services.AddComponent<DiamondSpec, DiamondView>("diamond", SampleJson.Default.DiamondSpec, DiamondSpec.DefaultSize, new DiamondSpecValidator(), outline: Outline.Diamond, descriptor: new DiamondSpecDescriptor());
            services.AddComponent<TagSpec, TagView>("tag", SampleJson.Default.TagSpec, TagSpec.DefaultSize, new TagSpecValidator(), outline: Outline.None, descriptor: new TagSpecDescriptor());
            services.AddComponent<FrameSpec, FrameView>("frame", SampleJson.Default.FrameSpec, FrameSpec.DefaultSize, new FrameSpecValidator(), descriptor: new FrameSpecDescriptor());
            services.AddComponent<CalloutSpec, CalloutView>("callout", SampleJson.Default.CalloutSpec, CalloutSpec.DefaultSize, new CalloutSpecValidator(), outline: Outline.None, descriptor: new CalloutSpecDescriptor());
            services.AddComponent<QuoteSpec, QuoteView>("quote", SampleJson.Default.QuoteSpec, QuoteSpec.DefaultSize, new QuoteSpecValidator(), outline: Outline.None, descriptor: new QuoteSpecDescriptor());
            services.AddComponent<KeySpec, KeyView>("key", SampleJson.Default.KeySpec, KeySpec.DefaultSize, new KeySpecValidator(), outline: Outline.None, descriptor: new KeySpecDescriptor());

            // Pictures.
            services.AddComponent<PersonSpec, PersonView>("person", SampleJson.Default.PersonSpec, PersonSpec.DefaultSize, new PersonSpecValidator(), outline: Outline.None, descriptor: new PersonSpecDescriptor());
            services.AddComponent<DatabaseSpec, DatabaseView>("database", SampleJson.Default.DatabaseSpec, DatabaseSpec.DefaultSize, new DatabaseSpecValidator(), outline: Outline.None, descriptor: new DatabaseSpecDescriptor());
            services.AddComponent<IconSpec, IconView>("icon", SampleJson.Default.IconSpec, IconSpec.DefaultSize, new IconSpecValidator(), outline: Outline.None, descriptor: new IconSpecDescriptor());
            services.AddComponent<ImageSpec, ImageView>("image", SampleJson.Default.ImageSpec, ImageSpec.DefaultSize, new ImageSpecValidator(), outline: Outline.None, descriptor: new ImageSpecDescriptor());
            services.AddComponent<StickerSpec, StickerView>("sticker", SampleJson.Default.StickerSpec, StickerSpec.DefaultSize, new StickerSpecValidator(), outline: Outline.None, descriptor: new StickerSpecDescriptor());
            services.AddComponent<WindowSpec, WindowView>("window", SampleJson.Default.WindowSpec, WindowSpec.DefaultSize, new WindowSpecValidator(), outline: Outline.None, descriptor: new WindowSpecDescriptor());

            // Data with parts a state can pick out.
            services.AddComponent<CodeSpec, CodeView>("code", SampleJson.Default.CodeSpec, CodeSpec.DefaultSize, new CodeSpecValidator(), descriptor: new CodeSpecDescriptor());
            services.AddComponent<ListSpec, ListView>("list", SampleJson.Default.ListSpec, ListSpec.DefaultSize, new ListSpecValidator(), descriptor: new ListSpecDescriptor());
            services.AddComponent<TableSpec, TableView>("table", SampleJson.Default.TableSpec, TableSpec.DefaultSize, new TableSpecValidator(), descriptor: new TableSpecDescriptor());
            services.AddComponent<StackSpec, StackView>("stack", SampleJson.Default.StackSpec, StackSpec.DefaultSize, new StackSpecValidator(), outline: Outline.None, descriptor: new StackSpecDescriptor());
            services.AddComponent<ArraySpec, ArrayView>("array", SampleJson.Default.ArraySpec, ArraySpec.DefaultSize, new ArraySpecValidator(), outline: Outline.None, descriptor: new ArraySpecDescriptor());
            services.AddComponent<BarsSpec, BarsView>("bars", SampleJson.Default.BarsSpec, BarsSpec.DefaultSize, new BarsSpecValidator(), descriptor: new BarsSpecDescriptor());
            services.AddComponent<CounterSpec, CounterView>("counter", SampleJson.Default.CounterSpec, CounterSpec.DefaultSize, new CounterSpecValidator(), descriptor: new CounterSpecDescriptor());
            services.AddComponent<ProgressSpec, ProgressView>("progress", SampleJson.Default.ProgressSpec, ProgressSpec.DefaultSize, new ProgressSpecValidator(), outline: Outline.None, descriptor: new ProgressSpecDescriptor());

            // Lines and pen marks.
            services.AddComponent<ArrowSpec, ArrowView>("arrow", SampleJson.Default.ArrowSpec, ArrowSpec.LabelSize, line: new ArrowSpecLine(), descriptor: new ArrowSpecDescriptor());
            services.AddComponent<LineSpec, LineView>("line", SampleJson.Default.LineSpec, LineSpec.LabelSize, line: new LineSpecLine(), descriptor: new LineSpecDescriptor());
            services.AddComponent<LinkSpec, LinkView>("link", SampleJson.Default.LinkSpec, LinkSpec.LabelSize, line: new LinkSpecLine(), descriptor: new LinkSpecDescriptor());
            services.AddComponent("stroke", SampleJson.Default.StrokeSpec, stroke: new StrokeSpecStroke(), descriptor: new StrokeSpecDescriptor());

            // Step actions with a view beside a component.
            services.AddStepAction<PopupSpec, PopupView>("popup", SampleJson.Default.PopupSpec, PopupSpec.DefaultSize, new PopupSpecValidator(), place: new PopupSpecPlace(), descriptor: new PopupSpecDescriptor());
            services.AddStepAction<CaptionSpec, CaptionView>("caption", SampleJson.Default.CaptionSpec, CaptionSpec.DefaultSize, new CaptionSpecValidator(), place: new CaptionSpecPlace(), descriptor: new CaptionSpecDescriptor());
            services.AddStepAction<BannerSpec, BannerView>("banner", SampleJson.Default.BannerSpec, BannerSpec.DefaultSize, new BannerSpecValidator(), place: new BannerSpecPlace(), descriptor: new BannerSpecDescriptor());
            services.AddStepAction<PointSpec, PointView>("point", SampleJson.Default.PointSpec, PointSpec.DefaultSize, new PointSpecValidator(), place: new PointSpecPlace(), descriptor: new PointSpecDescriptor());
            services.AddStepAction<NumberSpec, NumberView>("number", SampleJson.Default.NumberSpec, NumberSpec.DefaultSize, new NumberSpecValidator(), place: new NumberSpecPlace(), descriptor: new NumberSpecDescriptor());

            // Step actions that ask the reader something and raise an event with the answer.
            services.AddStepAction<ChooseSpec, ChooseView>("choose", SampleJson.Default.ChooseSpec, ChooseSpec.DefaultSize, new ChooseSpecValidator(),
                place: new ChooseSpecPlace(), descriptor: new ChooseSpecDescriptor(), raises: [typeof(Answered)], reportsDone: true);

            // Step actions that apply an effect to components. Those whose animation plays once (shake, bounce, appear,
            // strike, mark) report done when it ends, through Fx; the rest are done as soon as they start, since they last
            // or repeat while the state plays.
            services.AddStepAction("highlight", SampleJson.Default.HighlightSpec, new HighlightSpecValidator(), new HighlightSpecReferences(), new HighlightSpecEffects(), descriptor: new HighlightSpecDescriptor());
            services.AddStepAction("pulse", SampleJson.Default.PulseSpec, new ComponentsValidator<PulseSpec>(pulse => pulse.Components, "pulse"), new ComponentsReferences<PulseSpec>(pulse => pulse.Components, (pulse, ids) => pulse with { Components = ids }), new ComponentsEffect<PulseSpec>(pulse => pulse.Components, _ => new Pulse()), descriptor: new PulseSpecDescriptor());
            services.AddStepAction("shake", SampleJson.Default.ShakeSpec, new ComponentsValidator<ShakeSpec>(shake => shake.Components, "shake"), new ComponentsReferences<ShakeSpec>(shake => shake.Components, (shake, ids) => shake with { Components = ids }), new ComponentsEffect<ShakeSpec>(shake => shake.Components, _ => new Shake()), descriptor: new ShakeSpecDescriptor(), reportsDone: true);
            services.AddStepAction("bounce", SampleJson.Default.BounceSpec, new ComponentsValidator<BounceSpec>(bounce => bounce.Components, "bounce"), new ComponentsReferences<BounceSpec>(bounce => bounce.Components, (bounce, ids) => bounce with { Components = ids }), new ComponentsEffect<BounceSpec>(bounce => bounce.Components, _ => new Bounce()), descriptor: new BounceSpecDescriptor(), reportsDone: true);
            services.AddStepAction("appear", SampleJson.Default.AppearSpec, new ComponentsValidator<AppearSpec>(appear => appear.Components, "appear"), new ComponentsReferences<AppearSpec>(appear => appear.Components, (appear, ids) => appear with { Components = ids }), new ComponentsEffect<AppearSpec>(appear => appear.Components, _ => new Appear()), descriptor: new AppearSpecDescriptor(), reportsDone: true);
            services.AddStepAction("spin", SampleJson.Default.SpinSpec, new ComponentsValidator<SpinSpec>(spin => spin.Components, "spin"), new ComponentsReferences<SpinSpec>(spin => spin.Components, (spin, ids) => spin with { Components = ids }), new ComponentsEffect<SpinSpec>(spin => spin.Components, _ => new Spin()), descriptor: new SpinSpecDescriptor());
            services.AddStepAction("blink", SampleJson.Default.BlinkSpec, new ComponentsValidator<BlinkSpec>(blink => blink.Components, "blink"), new ComponentsReferences<BlinkSpec>(blink => blink.Components, (blink, ids) => blink with { Components = ids }), new ComponentsEffect<BlinkSpec>(blink => blink.Components, _ => new Blink()), descriptor: new BlinkSpecDescriptor());
            services.AddStepAction("strike", SampleJson.Default.StrikeSpec, new ComponentsValidator<StrikeSpec>(strike => strike.Components, "strike"), new ComponentsReferences<StrikeSpec>(strike => strike.Components, (strike, ids) => strike with { Components = ids }), new ComponentsEffect<StrikeSpec>(strike => strike.Components, _ => new Strike()), descriptor: new StrikeSpecDescriptor(), reportsDone: true);
            services.AddStepAction("mark", SampleJson.Default.MarkSpec, new ComponentsValidator<MarkSpec>(mark => mark.Components, "mark"), new ComponentsReferences<MarkSpec>(mark => mark.Components, (mark, ids) => mark with { Components = ids }), new ComponentsEffect<MarkSpec>(mark => mark.Components, mark => new Mark(mark.Kind)), descriptor: new MarkSpecDescriptor(), reportsDone: true);
            services.AddStepAction("glow", SampleJson.Default.GlowSpec, new ComponentsValidator<GlowSpec>(glow => glow.Components, "glow"), new ComponentsReferences<GlowSpec>(glow => glow.Components, (glow, ids) => glow with { Components = ids }), new ComponentsEffect<GlowSpec>(glow => glow.Components, glow => new Glow(glow.Colour)), descriptor: new GlowSpecDescriptor());
            services.AddStepAction("type", SampleJson.Default.TypeSpec, new ComponentsValidator<TypeSpec>(type => type.Components, "type"), new ComponentsReferences<TypeSpec>(type => type.Components, (type, ids) => type with { Components = ids }), new ComponentsEffect<TypeSpec>(type => type.Components, _ => new Typewrite()), descriptor: new TypeSpecDescriptor());
            services.AddStepAction("count", SampleJson.Default.CountSpec, references: new ComponentReferences<CountSpec>(count => count.Component), effects: new ComponentEffect<CountSpec>(count => count.Component, count => new CountTo(count.Value)), descriptor: new CountSpecDescriptor());
            services.AddStepAction("fill", SampleJson.Default.FillSpec, new FillSpecValidator(), new ComponentReferences<FillSpec>(fill => fill.Component), new ComponentEffect<FillSpec>(fill => fill.Component, fill => new FillTo(fill.Value)), descriptor: new FillSpecDescriptor());
            services.AddStepAction("pick", SampleJson.Default.PickSpec, new PickSpecValidator(), new ComponentReferences<PickSpec>(pick => pick.Component), new ComponentEffect<PickSpec>(pick => pick.Component, pick => new Pick(pick.Positions)), descriptor: new PickSpecDescriptor());
            services.AddStepAction("hide", SampleJson.Default.HideSpec, new ComponentsValidator<HideSpec>(hide => hide.Components, "hide"), new ComponentsReferences<HideSpec>(hide => hide.Components, (hide, ids) => hide with { Components = ids }), new ComponentsEffect<HideSpec>(hide => hide.Components, _ => new Hidden()), descriptor: new HideSpecDescriptor());
            services.AddStepAction("move", SampleJson.Default.MoveSpec, new MoveSpecValidator(), new ComponentReferences<MoveSpec>(move => move.Component), new ComponentEffect<MoveSpec>(move => move.Component, move => new MoveTo(move.To, move.Via ?? [], move.Seconds ?? 1.6, move.Repeat)), descriptor: new MoveSpecDescriptor());

            // The pieces built for each subject's lessons, each registered in its own file under Specs/Subjects.
            services.AddChemistrySpecs();
            services.AddBiologySpecs();
            services.AddProgrammingSpecs();

            return services;
        }
    }
}
