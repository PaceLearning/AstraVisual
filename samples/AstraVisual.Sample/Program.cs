using AstraVisual;
using AstraVisual.Sample;
using AstraVisual.Sample.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAstraVisual();
builder.Services.AddComponent<CardSpec, CardView>("card", SampleJson.Default.CardSpec, CardSpec.DefaultSize, new CardSpecValidator());
builder.Services.AddComponent<ArrowSpec, ArrowView>("arrow", SampleJson.Default.ArrowSpec, ArrowSpec.LabelSize, line: new ArrowSpecLine());
builder.Services.AddStepAction("highlight", SampleJson.Default.HighlightSpec, new HighlightSpecValidator(), new HighlightSpecReferences(), new HighlightSpecEffects());

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
