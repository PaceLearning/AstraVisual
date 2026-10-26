using AstraVisual;
using AstraVisual.Sample;
using AstraVisual.Sample.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddComponent("card", SampleJson.Default.CardSpec);
builder.Services.AddStepAction("highlight", SampleJson.Default.HighlightSpec);

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
