using AstraVisual;
using AstraVisual.Sample;
using AstraVisual.Sample.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAstraVisual();
builder.Services.AddComponent<CardSpec, CardView>("card", SampleJson.Default.CardSpec, CardSpec.DefaultSize, new CardSpecValidator());
builder.Services.AddComponent<ArrowSpec, ArrowView>("arrow", SampleJson.Default.ArrowSpec, ArrowSpec.LabelSize, line: new ArrowSpecLine());
builder.Services.AddComponent("stroke", SampleJson.Default.StrokeSpec, stroke: new StrokeSpecStroke());
builder.Services.AddComponent<NoteSpec, NoteView>("note", SampleJson.Default.NoteSpec, NoteSpec.DefaultSize, new NoteSpecValidator(), outline: Outline.None);
builder.Services.AddStepAction("highlight", SampleJson.Default.HighlightSpec, new HighlightSpecValidator(), new HighlightSpecReferences(), new HighlightSpecEffects());
builder.Services.AddStepAction<PopupSpec, PopupView>("popup", SampleJson.Default.PopupSpec, PopupSpec.DefaultSize, new PopupSpecValidator(), place: new PopupSpecPlace());

// The live board every open page shows, and an MCP server at /mcp that lets an AI change it while people watch. Only for
// the demo; the library leaves where a board lives to the app.
builder.Services.AddSingleton<LiveBoard>();
builder.Services.AddMcpServer().WithHttpTransport().WithTools<BoardTools>();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapMcp("/mcp");
app.Run();
