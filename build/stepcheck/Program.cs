using System.Reflection;
using System.Text.Json;
using AstraVisual;
using AstraVisual.Canvas;
using AstraVisual.Sample;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

// With --dump, prints the board JSON of one lesson page out of a built sample assembly instead, which recovers a page
// whose source was lost: dotnet StepCheck.dll --dump <path to AstraVisual.Sample.dll> <page class name>.
if (args.Length == 3 && args[0] == "--dump")
{
    var loaded = Assembly.LoadFrom(args[1]);
    var pageType = loaded.GetTypes().FirstOrDefault(each => each.Name == args[2]);
    var dumped = pageType?.GetField("Json", BindingFlags.NonPublic | BindingFlags.Static)?.GetRawConstantValue() as string;

    Console.Out.Write(dumped ?? "");

    return dumped is null ? 1 : 0;
}

// The lesson pages to play, by class name, or every lesson page when none is given.
var pages = args.Length > 0 ? args : ["Chemistry", "Biology", "Programming", "Chemistry2", "Biology2", "Programming2", "Api", "WeatherApi"];
var services = new ServiceCollection();

services.AddLogging();
services.AddAstraVisual();
services.AddSampleSpecs();
services.AddSingleton<IJSRuntime, NoJs>();

await using var provider = services.BuildServiceProvider();
var checker = provider.GetRequiredService<BoardChecker>();
var assembly = typeof(CardSpec).Assembly;
var failures = 0;

foreach (var page in pages)
{
    var type = assembly.GetTypes().FirstOrDefault(each => each.Name == page);
    var json = type?.GetField("Json", BindingFlags.NonPublic | BindingFlags.Static)?.GetRawConstantValue() as string;

    if (json is null)
    {
        Console.WriteLine($"{page}: no lesson page with a Json const.");
        failures++;
        continue;
    }

    using var document = JsonDocument.Parse(json);
    var result = checker.Check(document.RootElement);

    if (result is not ReadResult<BoardSpec>.Read { Spec: var board })
    {
        Console.WriteLine($"{page}: the board does not check.");

        foreach (var problem in (result as ReadResult<BoardSpec>.Failed)?.Problems ?? [])
            Console.WriteLine($"  {problem.Path}: {problem.Message}");

        failures++;
        continue;
    }

    // What the linter sees is reported too, so a page is laid out cleanly before anyone looks at it.
    foreach (var warning in provider.GetRequiredService<BoardLinter>().Lint(board))
        Console.WriteLine($"{page}: lint: {warning}");

    await using var renderer = new StepRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
    var order = StateOrder.Find(board);
    var broken = new List<string>();

    await renderer.Dispatcher.InvokeAsync(async () =>
    {
        var root = renderer.BeginRenderingComponent(typeof(Harness), ParameterView.FromDictionary(new Dictionary<string, object?> { ["Spec"] = board }));

        await root.QuiescenceTask;

        // The board's own Next is pressed for each state in the default order, the way a learner does, and the board
        // is expected to land on it, since a lesson page has no handlers; then the views' own timers (counting, typing)
        // are given time to render a few frames.
        foreach (var state in order)
        {
            await Harness.Current!.Board!.Next();
            await root.QuiescenceTask;
            await Task.Delay(int.TryParse(Environment.GetEnvironmentVariable("STEP_WAIT"), out var wait) ? wait : 400);

            if (Harness.Current.State != state.Name)
                broken.Add($"state {state.Name} ({state.Spec.Title}): Next went to {Harness.Current.State ?? "the whole board"} instead.");

            foreach (var error in renderer.TakeErrors())
                broken.Add($"state {state.Name} ({state.Spec.Title}): {error}");
        }

        // And Back again, ending on the whole board.
        foreach (var state in order.Reverse().Skip(1).Select(each => (string?)each.Name).Append(null))
        {
            await Harness.Current!.Board!.Back();
            await root.QuiescenceTask;
            await Task.Delay(100);

            if (Harness.Current.State != state)
                broken.Add($"back to {state ?? "the whole board"}: Back went to {Harness.Current.State ?? "the whole board"} instead.");

            foreach (var error in renderer.TakeErrors())
                broken.Add($"back to {state ?? "the whole board"}: {error}");
        }
    });

    Console.WriteLine(broken.Count == 0 ? $"{page}: {order.Count} states forward and back, no render errors." : $"{page}: {broken.Count} render error(s)");

    foreach (var line in broken)
        Console.WriteLine($"  {line}");

    failures += broken.Count;
}

return failures == 0 ? 0 : 1;

/// <summary>
/// Shows a board and follows the state it moves to, the way the lesson page does, with its holds paused so only the
/// program's own Next and Back move it.
/// </summary>
public sealed class Harness : ComponentBase
{
    /// <summary>The harness on show, so the program can move its board.</summary>
    public static Harness? Current { get; private set; }

    /// <summary>The board to show.</summary>
    [Parameter]
    public BoardSpec Spec { get; set; } = default!;

    /// <summary>The board shown, whose Next and Back the program presses.</summary>
    public Board? Board { get; private set; }

    /// <summary>The name of the state the board last moved to, or null for the whole board.</summary>
    public string? State { get; private set; }

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        Current = this;
    }

    /// <inheritdoc/>
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<Board>(0);
        builder.AddComponentParameter(1, nameof(Board.Spec), Spec);
        builder.AddComponentParameter(2, nameof(Board.State), State);
        builder.AddComponentParameter(3, nameof(Board.StateChanged), EventCallback.Factory.Create<string?>(this, to => State = to));
        builder.AddComponentParameter(4, nameof(Board.Paused), true);
        builder.AddComponentReferenceCapture(5, board => Board = (Board)board);
        builder.CloseComponent();
    }
}

/// <summary>Blazor's static renderer, keeping each render exception instead of throwing it, so every state is tried.</summary>
public sealed class StepRenderer(IServiceProvider services, ILoggerFactory loggers) : StaticHtmlRenderer(services, loggers)
{
    private readonly List<string> _errors = [];

    /// <summary>The exceptions since the last take, each as its message and the first frame of its trace.</summary>
    public IReadOnlyList<string> TakeErrors()
    {
        var taken = _errors.ToList();

        _errors.Clear();

        return taken;
    }

    /// <inheritdoc/>
    protected override void HandleException(Exception exception)
    {
        var frame = exception.StackTrace?.Split('\n').FirstOrDefault()?.Trim();

        _errors.Add($"{exception.GetType().Name}: {exception.Message} {frame}");
    }
}

/// <summary>No browser, so nothing can be invoked; the board only calls JavaScript after a render, which the static renderer never signals.</summary>
public sealed class NoJs : IJSRuntime
{
    /// <inheritdoc/>
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
    {
        throw new NotSupportedException("There is no browser.");
    }

    /// <inheritdoc/>
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
    {
        throw new NotSupportedException("There is no browser.");
    }
}
