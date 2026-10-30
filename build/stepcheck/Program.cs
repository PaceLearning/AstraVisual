using System.Reflection;
using System.Text.Json;
using AstraVisual;
using AstraVisual.Canvas;
using AstraVisual.Common;
using AstraVisual.Sample;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Components.Web;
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
var pages = args.Length > 0 ? args : ["Chemistry", "Biology", "Programming", "Chemistry2", "Biology2", "Programming2", "Api", "WeatherApi", "Events", "Terminal"];

// The pages whose states wait for the reader, played by what a reader does: clicks, answers, and the animations that
// a browser would end. Each move names where the board should land and, where it matters, how many visits the path has.
var scripts = new Dictionary<string, IReadOnlyList<Move>>
{
    ["Events"] =
    [
        new("Next to ask", (view, _) => view.Next(), "ask", 400, 1),
        new("Next while ask waits", (view, _) => view.Next(), "ask", 100, 1),
        new("a click on the app, which nobody listens for", (view, _) => view.Clicked("app", null), "ask", 100, 1),
        new("a click on the database", (view, _) => view.Clicked("database", null), "ask", 400, 1),
        new("the database's shake ends", (_, renderer) => renderer.Fire("onanimationend", new AnimationEventArgs { AnimationName = "shake" }), "ask", 100, 1),
        new("a click on the cache", (view, _) => view.Clicked("cache", null), "right", 400, 2),
        new("Next to miss", (view, _) => view.Next(), "miss", 400, 3),
        new("answering Ask again later", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Ask again later"), "miss", 600, 3),
        new("the cache's shake ends, and the board asks again", (_, renderer) => renderer.Fire("onanimationend", new AnimationEventArgs { AnimationName = "shake" }), "miss", 1800, 4),
        new("answering Ask the database", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Ask the database"), "load", 1200, 5),
        new("Back to the second miss", (view, _) => view.Back(), "miss", 100, 4),
        new("Back to the first miss", (view, _) => view.Back(), "miss", 100, 3),
        // Back shows the first miss as it was left, so the shake ending again raises no second done and nothing moves.
        new("the cache's shake ends again after Back", (_, renderer) => renderer.Fire("onanimationend", new AnimationEventArgs { AnimationName = "shake" }), "miss", 1800, 3),
        new("Back to right", (view, _) => view.Back(), "right", 100, 2),
        new("Back to ask", (view, _) => view.Back(), "ask", 100, 1),
        new("Back to the whole board", (view, _) => view.Back(), null, 100, 0),
    ],
    ["Chemistry"] =
    [
        .. new[] { "burns", "wants", "share", "formula", "count", "try" }.Select((state, at) => new Move($"Next to {state}", (view, _) => view.Next(), state, 400, at + 1)),
        new("Next while try waits", (view, _) => view.Next(), "try", 100, 6),
        new("answering Change H2O to H4O", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Change H2O to H4O"), "try", 600, 6),
        new("the water's shake ends, and the board asks again", (_, renderer) => renderer.Fire("onanimationend", new AnimationEventArgs { AnimationName = "shake" }), "try", 2800, 7),
        new("answering Write a 2 in front of H2O", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Write a 2 in front of H2O"), "hydrogen", 1200, 8),
        .. new[] { "recount", "balanced", "meaning", "heat", "spark", "flame" }.Select((state, at) => new Move($"Next to {state}", (view, _) => view.Next(), state, 400, at + 9)),
        .. new[] { "spark", "heat", "meaning", "balanced", "recount", "hydrogen", "try", "try", "count", "formula", "share", "wants", "burns" }.Select((state, at) => new Move($"Back to {state}", (view, _) => view.Back(), state, 100, 13 - at)),
        new("Back to the whole board", (view, _) => view.Back(), null, 100, 0),
    ],
    ["Terminal"] =
    [
        new("Next to two-ways", (view, _) => view.Next(), "two-ways", 400, 1),
        new("Next while two-ways waits", (view, _) => view.Next(), "two-ways", 100, 1),
        new("answering Clicking on a folder", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Clicking on a folder"), "clicking", 600, 2),
        .. new[] { "click-file", "who-opens", "shortcut" }.Select((state, at) => new Move($"Next to {state}", (view, _) => view.Next(), state, 400, at + 3)),
        // The end of the folder branch sends Next back to the question instead of on into the terminal branch.
        new("Next from shortcut back to two-ways", (view, _) => view.Next(), "two-ways", 400, 6),
        new("answering Using the terminal", (_, renderer) => renderer.Fire("onclick", new MouseEventArgs(), "Using the terminal"), "typing", 600, 7),
        .. new[] { "run", "where-is-py", "found-it", "reads", "prints", "banana", "not-recognized" }.Select((state, at) => new Move($"Next to {state}", (view, _) => view.Next(), state, 400, at + 8)),
        new("Next from not-recognized back to two-ways", (view, _) => view.Next(), "two-ways", 400, 15),
        new("Next while two-ways waits again", (view, _) => view.Next(), "two-ways", 100, 15),
        .. new[] { "not-recognized", "banana", "prints", "reads", "found-it", "where-is-py", "run", "typing", "two-ways", "shortcut", "who-opens", "click-file", "clicking", "two-ways" }.Select((state, at) => new Move($"Back to {state}", (view, _) => view.Back(), state, 100, 14 - at)),
        new("Back to the whole board", (view, _) => view.Back(), null, 100, 0),
    ],
};
var services = new ServiceCollection();

services.AddLogging();
services.AddAstraVisual();
services.AddSampleSpecs();
services.AddSingleton<IJSRuntime, NoJs>();

await using var provider = services.BuildServiceProvider();
var checker = provider.GetRequiredService<BoardChecker>();
var assembly = typeof(SampleSpecs).Assembly;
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
    var forward = int.TryParse(Environment.GetEnvironmentVariable("STEP_WAIT"), out var wait) ? wait : 400;

    // A plain lesson has no handlers, so the board's own Next is pressed for each state in the default order, the way a
    // learner does, and the board is expected to land on it; then Back again, ending on the whole board. A page whose
    // states wait for the reader is played by its own script instead.
    IReadOnlyList<Move> moves = scripts.TryGetValue(page, out var script) ? script : [
        .. order.Select(state => new Move($"Next to {state.Name} ({state.Spec.Title})", (view, _) => view.Next(), state.Name, forward)),
        .. order.Reverse().Skip(1).Select(each => (string?)each.Name).Append(null).Select(state => new Move($"Back to {state ?? "the whole board"}", (view, _) => view.Back(), state, 100)),
    ];

    await renderer.Dispatcher.InvokeAsync(async () =>
    {
        var root = renderer.BeginRenderingComponent(typeof(Harness), ParameterView.FromDictionary(new Dictionary<string, object?> { ["Spec"] = board }));

        await root.QuiescenceTask;

        // After each move the views' own timers (counting, typing) and the board's delayed gos are given time to run.
        foreach (var move in moves)
        {
            await move.Do(Harness.Current!.Board!, renderer);
            await root.QuiescenceTask;
            await Task.Delay(move.Wait);

            if (Harness.Current.State != move.Lands)
                broken.Add($"{move.Says}: the board went to {Harness.Current.State ?? "the whole board"} instead of {move.Lands ?? "the whole board"}.");

            if (move.Visits is { } visits && Harness.Current.Board!.Path.Count != visits)
                broken.Add($"{move.Says}: the path has {Harness.Current.Board!.Path.Count} visits instead of {visits}.");

            foreach (var error in renderer.TakeErrors())
                broken.Add($"{move.Says}: {error}");
        }
    });

    Console.WriteLine(broken.Count == 0 ? $"{page}: {moves.Count} moves over {order.Count} states, no render errors." : $"{page}: {broken.Count} render error(s)");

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

/// <summary>One thing the check does to a board, and where the board should be afterwards.</summary>
/// <param name="Says">What the move is, as a report names it.</param>
/// <param name="Do">The move, given the board and the renderer, which can fire browser events.</param>
/// <param name="Lands">The name of the state the board should be on afterwards, or null for the whole board.</param>
/// <param name="Wait">How long to let timers run afterwards, in milliseconds.</param>
/// <param name="Visits">How many visits the path should have afterwards, or null to leave it unchecked.</param>
public sealed record Move(string Says, Func<Board, StepRenderer, Task> Do, string? Lands, int Wait, int? Visits = null);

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

    /// <summary>
    /// Hands an event to every element on show with a handler named <paramref name="name"/>, such as <c>onclick</c>, the
    /// way a browser would; with <paramref name="text"/>, only to elements holding exactly that text, such as a button's
    /// words. The elements are found again before each one, since a handler may render the page anew.
    /// </summary>
    // Blazor marks the render tree types as internal detail, which is what a check like this needs to read.
#pragma warning disable BL0006
    public async Task Fire(string name, EventArgs args, string? text = null)
    {
        for (var reached = 0; Find(name, text) is { } found && reached < found.Count; reached++)
            await DispatchEventAsync(found[reached], null, args);
    }

    // The ids of the handlers named name on the elements now on show, walking every component from the first one
    // rendered.
    private List<ulong> Find(string name, string? text)
    {
        var handlers = new List<ulong>();
        var components = new Stack<int>([0]);

        while (components.TryPop(out var component))
        {
            var frames = GetCurrentRenderTreeFrames(component);

            for (var i = 0; i < frames.Count; i++)
            {
                var frame = frames.Array[i];

                if (frame.FrameType == RenderTreeFrameType.Component)
                    components.Push(frame.ComponentId);

                if (frame.FrameType != RenderTreeFrameType.Element)
                    continue;

                var subtree = frames.Array.AsSpan(i + 1, frame.ElementSubtreeLength - 1).ToArray();
                var handler = subtree.TakeWhile(each => each.FrameType == RenderTreeFrameType.Attribute).FirstOrDefault(each => each.AttributeName == name).AttributeEventHandlerId;
                var holds = text is null || subtree.Any(each => each.FrameType == RenderTreeFrameType.Text && each.TextContent == text);

                if (handler != 0 && holds)
                    handlers.Add(handler);
            }
        }

        return handlers;
    }
#pragma warning restore BL0006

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
