using AstraVisual;
using AstraVisual.Mcp;
using AstraVisual.Sample;
using AstraVisual.Sample.Components;

var builder = WebApplication.CreateBuilder(args);
// While developing, a circuit that dies tells the browser console why, instead of only that the connection closed. A
// lesson page hands its whole board JSON to the Lesson component as a parameter, which the browser sends back when the
// circuit starts, so the hub takes messages well past SignalR's 32 KB default; past that limit it closes the connection
// without a word.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options => options.DetailedErrors = builder.Environment.IsDevelopment())
    .AddHubOptions(options => options.MaximumReceiveMessageSize = 1024 * 1024);
builder.Services.AddAstraVisual();
// Every component, step action and effect the sample knows, listed in Specs/SampleSpecs.cs.
builder.Services.AddSampleSpecs();

// The live board every open page shows, and an MCP server at /mcp that lets an AI change it while people watch. Only for
// the demo; the library leaves where a board lives to the app.
builder.Services.AddSingleton<LiveBoard>();
builder.Services.AddSingleton<IBoardStore>(services => services.GetRequiredService<LiveBoard>());
builder.Services.AddMcpServer().WithHttpTransport().WithAstraVisualTools().WithTools<LiveTools>();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.MapMcp("/mcp");
app.Run();
