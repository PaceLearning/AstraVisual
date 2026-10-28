using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AstraVisual.Tests;

/// <summary>Raised when the reader answers a test question, with the answer they gave.</summary>
/// <param name="Value">The answer.</param>
public sealed record Answered(string Value) : BoardEvent;

/// <summary>Which answers a test handler listens for.</summary>
public sealed record AnsweredMatch : IEventMatch<Answered>
{
    /// <summary>Only this answer, or null for any.</summary>
    public string? Is { get; init; }

    /// <summary>Any answer but this one, or null to leave none out.</summary>
    public string? IsNot { get; init; }

    /// <inheritdoc />
    public bool Fits(Answered answered) => (Is is null || Is == answered.Value) && (IsNot is null || IsNot != answered.Value);
}

/// <summary>The test match's own rule: it says one thing, not two that fight.</summary>
public sealed class AnsweredMatchValidator : AbstractValidator<AnsweredMatch>
{
    /// <summary>Builds the match rule.</summary>
    public AnsweredMatchValidator()
    {
        RuleFor(match => match).Must(match => match.Is is null || match.IsNot is null).WithMessage("Give is or isNot, not both.");
    }
}

/// <summary>Tells the AI when the test event is raised and what its match fields mean.</summary>
public sealed class AnsweredDescriptor : EventDescriptor<Answered, AnsweredMatch>
{
    /// <summary>Describes the test event.</summary>
    public AnsweredDescriptor()
    {
        Describe("Raised when the reader answers a question. Its source is the question's id.");
        Field(match => match.Is, "Only this answer.");
        Field(match => match.IsNot, "Any answer but this one.");
        Example(new AnsweredMatch { Is = "Ask the database" });
    }
}

/// <summary>A test question, whose view raises answered.</summary>
public sealed record AskSpec : StepActionSpec;

/// <summary>The test question's view, which draws nothing.</summary>
public sealed class AskView : StepActionView<AskSpec>;

/// <summary>A test action without a view, which doesn't report done.</summary>
public sealed record PingSpec : StepActionSpec;

/// <summary>A test box, which raises nothing.</summary>
public sealed record BlockSpec : ComponentSpec;

/// <summary>The source generated JSON information for the test pieces and match.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AnsweredMatch))]
[JsonSerializable(typeof(AskSpec))]
[JsonSerializable(typeof(PingSpec))]
[JsonSerializable(typeof(BlockSpec))]
internal sealed partial class GraphJson : JsonSerializerContext;

/// <summary>Checks the board check, linter, guide and outline on states joined by events.</summary>
public sealed class StateGraphTests
{
    private const string Components = """
        "components": [
          { "type": "block", "id": "app", "at": { "x": 0, "y": 0 } },
          { "type": "block", "id": "cache", "at": { "x": 400, "y": 0 } }
        ]
        """;

    private static ServiceProvider Services()
    {
        var services = new ServiceCollection();

        services.AddAstraVisual();
        services.AddComponent("block", GraphJson.Default.BlockSpec);
        services.AddStepAction<AskSpec, AskView>("ask", GraphJson.Default.AskSpec, new Size(200, 100), raises: [typeof(Answered)], reportsDone: true);
        services.AddStepAction("ping", GraphJson.Default.PingSpec);
        services.AddEvent<Answered, AnsweredMatch>("answered", GraphJson.Default.AnsweredMatch, validator: new AnsweredMatchValidator(), descriptor: new AnsweredDescriptor());

        return services.BuildServiceProvider();
    }

    // The paths of every problem the checker finds on a board with the test components and these states.
    private static IReadOnlyList<Problem> Problems(string states)
    {
        using var json = JsonDocument.Parse($$"""{ {{Components}}, "states": {{states}} }""");
        var result = Services().GetRequiredService<BoardChecker>().Check(json.RootElement);

        return result is ReadResult<BoardSpec>.Failed failed ? failed.Problems : [];
    }

    // The warnings the linter gives on a board with the test components and these states, which must pass the check.
    private static IReadOnlyList<string> Warnings(string states)
    {
        var services = Services();
        using var json = JsonDocument.Parse($$"""{ {{Components}}, "states": {{states}} }""");
        var board = Assert.IsType<ReadResult<BoardSpec>.Read>(services.GetRequiredService<BoardChecker>().Check(json.RootElement)).Spec;

        return services.GetRequiredService<BoardLinter>().Lint(board);
    }

    // The paths the board rules alone refuse on a board built in code, which reading would have refused already.
    private static IReadOnlyList<string> Refused(params HandlerSpec[] handlers)
    {
        var board = new BoardSpec { Components = [], States = [new StateSpec { Id = "only" }], On = handlers };

        return [.. Services().GetRequiredService<BoardValidator>().Validate(board).Errors.Select(failure => failure.PropertyName)];
    }

    [Fact]
    public void StateIdsAreUniqueAcrossNesting()
    {
        var problems = Problems("""[{ "id": "a", "states": [{ "id": "b" }] }, { "id": "b" }]""");

        Assert.Equal("states[1].id", Assert.Single(problems).Path);
    }

    [Fact]
    public void StatesNestAtMostFourDeep()
    {
        var problems = Problems("""[{ "id": "1", "states": [{ "id": "2", "states": [{ "id": "3", "states": [{ "id": "4", "states": [{ "id": "5" }] }] }] }] }]""");

        Assert.Equal("states[0].states[0].states[0].states[0].states[0]", Assert.Single(problems).Path);
    }

    [Fact]
    public void EveryStateNeedsAnIdOnceTheBoardUsesHandlersOrNesting()
    {
        // A plain list may leave ids out; a handler anywhere, or a state inside a state, needs them all.
        Assert.Empty(Problems("""[{ "title": "One" }, { "title": "Two" }]"""));
        Assert.Equal(["states[1].id"], Problems("""[{ "id": "a", "on": [{ "event": "next", "go": "end" }] }, { "title": "Two" }]""").Select(problem => problem.Path));
        Assert.Equal(["states[0].states[0].id"], Problems("""[{ "id": "a", "states": [{ "title": "Inner" }] }]""").Select(problem => problem.Path));
    }

    [Fact]
    public void WaitAndHoldSitOnlyOnStatesWithoutStatesInside()
    {
        var problems = Problems("""[{ "id": "a", "wait": true, "hold": 1000, "states": [{ "id": "b", "wait": true, "on": [{ "event": "clicked", "from": "cache", "go": "end" }] }] }]""");

        Assert.Equal(["states[0].wait", "states[0].hold"], problems.Select(problem => problem.Path));
    }

    [Fact]
    public void GoNamesAStateOrAWord()
    {
        var problems = Problems("""[{ "id": "a", "on": [{ "event": "next", "go": "nowhere" }, { "event": "next", "go": "end" }, { "event": "next", "go": "a" }] }]""");

        Assert.Equal("states[0].on[0].go", Assert.Single(problems).Path);
    }

    [Fact]
    public void EventMustBeRegistered()
    {
        Assert.Equal("on[0].event", Assert.Single(Refused(new HandlerSpec { Event = "answred", Go = "next" })));
    }

    [Fact]
    public void FromMustExistAndRaiseTheEvent()
    {
        // The question raises answered and the block doesn't; clicked comes from components, so not from the question.
        var problems = Problems("""
            [{ "id": "a", "actions": [{ "do": "ask", "id": "q" }], "on": [
              { "event": "answered", "from": "q", "go": "next" },
              { "event": "answered", "from": "cache", "go": "next" },
              { "event": "clicked", "from": "q", "go": "next" },
              { "event": "clicked", "from": "cache", "go": "next" }
            ] }]
            """);

        Assert.Equal(["states[0].on[1].from", "states[0].on[2].from"], problems.Select(problem => problem.Path));
    }

    [Fact]
    public void MatchIsCheckedByItsEventsValidator()
    {
        var problems = Problems("""[{ "id": "a", "actions": [{ "do": "ask", "id": "q" }], "on": [{ "event": "answered", "from": "q", "match": { "is": "Yes", "isNot": "No" }, "go": "next" }] }]""");

        Assert.Equal("Give is or isNot, not both.", Assert.Single(problems, problem => problem.Path.StartsWith("states[0].on[0].match", StringComparison.Ordinal)).Message);
    }

    [Fact]
    public void MatchOnAnEventWithoutOneIsRefused()
    {
        Assert.Equal("on[0].match", Assert.Single(Refused(new HandlerSpec { Event = "next", Match = new AnsweredMatch { Is = "Yes" }, Go = "end" })));
    }

    [Fact]
    public void HandlerNeedsADoOrAGo()
    {
        Assert.Equal("on[0]", Assert.Single(Refused(new HandlerSpec { Event = "next" })));
    }

    [Fact]
    public void ActionIdsAreUniqueOnTheBoard()
    {
        var problems = Problems("""[{ "id": "a", "actions": [{ "do": "ping", "id": "p" }] }, { "id": "b", "on": [{ "event": "next", "do": [{ "do": "ping", "id": "p" }] }] }]""");

        Assert.Equal("states[1].on[0].do[0].id", Assert.Single(problems).Path);
    }

    [Fact]
    public void PlainListHasNoWarnings()
    {
        Assert.Empty(Warnings("""[{ "title": "One" }, { "title": "Two" }, { "title": "Three" }]"""));
    }

    [Fact]
    public void StateNothingReachesIsWarned()
    {
        var warnings = Warnings("""[{ "id": "ask", "title": "Ask", "wait": true, "on": [{ "event": "clicked", "from": "cache", "go": "end" }] }, { "id": "lost", "title": "Lost" }]""");

        Assert.StartsWith("State 'lost' can't be reached", Assert.Single(warnings));
    }

    [Fact]
    public void WaitWithNoWayOnIsWarned()
    {
        var warnings = Warnings("""[{ "id": "ask", "title": "Ask", "wait": true, "on": [{ "event": "clicked", "from": "cache", "do": [{ "do": "ping" }] }] }, { "id": "after", "title": "After" }]""");

        // The state after it can't be reached either, since the reader never leaves the first.
        Assert.Contains(warnings, warning => warning.StartsWith("State 'ask' waits", StringComparison.Ordinal));
    }

    [Fact]
    public void LoopWithNothingToDoIsWarned()
    {
        var warnings = Warnings("""[{ "id": "a", "title": "A", "hold": 1000 }, { "id": "b", "title": "B", "hold": 1000, "on": [{ "event": "next", "go": "a" }] }]""");

        Assert.StartsWith("States 'a' and 'b' move on by themselves in a loop", Assert.Single(warnings));
    }

    [Fact]
    public void TwoGosOnOneEventAreWarned()
    {
        var warnings = Warnings("""[{ "id": "a", "title": "A", "on": [{ "event": "clicked", "from": "cache", "go": "b" }, { "event": "clicked", "go": "c" }] }, { "id": "b", "title": "B" }, { "id": "c", "title": "C" }]""");

        Assert.StartsWith("The handlers at states[0].on[0] and states[0].on[1] both go somewhere when clicked from 'cache' comes", Assert.Single(warnings));
    }

    [Fact]
    public void TwoGosFromAComponentAndItsPartAreWarned()
    {
        // A click on a part fits a handler from the whole component as well, so the two clash; two parts don't.
        var services = Services();
        var board = new BoardSpec
        {
            Components = [new BlockSpec { Id = "cell" }],
            States =
            [
                new StateSpec { Id = "a", Title = "A", On = [new HandlerSpec { Event = "clicked", From = "cell#nucleus", Go = "b" }, new HandlerSpec { Event = "clicked", From = "cell", Go = "c" }, new HandlerSpec { Event = "clicked", From = "cell#wall", Go = "c" }] },
                new StateSpec { Id = "b", Title = "B" },
                new StateSpec { Id = "c", Title = "C" },
            ],
        };
        var rivals = services.GetRequiredService<BoardLinter>().Lint(board).Where(warning => warning.StartsWith("The handlers at", StringComparison.Ordinal)).ToList();

        Assert.Equal(2, rivals.Count);
        Assert.Contains(rivals, warning => warning.StartsWith("The handlers at states[0].on[0] and states[0].on[1]", StringComparison.Ordinal));
        Assert.Contains(rivals, warning => warning.StartsWith("The handlers at states[0].on[1] and states[0].on[2]", StringComparison.Ordinal));
    }

    [Fact]
    public void DoneChainWhoseGoWontWaitIsWarnedThoughItsActionsDo()
    {
        var warnings = Warnings("""[{ "id": "a", "title": "A", "actions": [{ "do": "ping", "id": "p" }], "on": [{ "event": "done", "from": "p", "do": [{ "do": "ping", "after": 500 }], "go": "b" }] }, { "id": "b", "title": "B" }]""");

        Assert.StartsWith("The handler at states[0].on[0] waits for done from 'p'", Assert.Single(warnings));
    }

    [Fact]
    public void DeletingAComponentDropsAHandlerLeftWithNothingToDo()
    {
        // The first handler only hid the cache, so it goes with it; the second still has its go, so it stays without a do.
        var services = new ServiceCollection();

        services.AddAstraVisual();
        services.AddComponent("block", GraphJson.Default.BlockSpec);
        services.AddStepAction("hide", TimelineJson.Default.HideSpec, references: new HideReferences(), effects: new HideEffects());

        var board = new BoardSpec
        {
            Components = [new BlockSpec { Id = "app" }, new BlockSpec { Id = "cache" }],
            States = [new StateSpec { Id = "a", On = [new HandlerSpec { Event = "next", Do = [new HideSpec { Component = "cache" }] }, new HandlerSpec { Event = "next", Do = [new HideSpec { Component = "cache" }], Go = "end" }] }],
        };
        var deleted = services.BuildServiceProvider().GetRequiredService<BoardDeleter>().Delete(board, ["cache"]);
        var handler = Assert.Single(deleted.States![0].On!);

        Assert.Equal("end", handler.Go);
        Assert.Null(handler.Do);
    }

    [Fact]
    public void DoneChainThatWontWaitIsWarned()
    {
        // The question reports done, so a chain on it waits; the ping doesn't.
        var warnings = Warnings("""[{ "id": "a", "title": "A", "actions": [{ "do": "ping", "id": "p" }, { "do": "ask", "id": "q" }], "on": [{ "event": "done", "from": "p", "go": "b" }, { "event": "done", "from": "q", "do": [{ "do": "ping" }] }] }, { "id": "b", "title": "B" }]""");

        Assert.StartsWith("The handler at states[0].on[0] waits for done from 'p'", Assert.Single(warnings));
    }

    [Fact]
    public void GuideListsEventsAndWhatRaisesThem()
    {
        var guide = Services().GetRequiredService<BoardGuide>().Write().Replace("\r\n", "\n");

        Assert.Contains("## States and events", guide);
        Assert.Contains("#### \"clicked\"", guide);
        Assert.Contains("#### \"answered\"\nRaised when the reader answers a question. Its source is the question's id.\nMatch fields:\n- \"is\" (text, optional): Only this answer.", guide);
        Assert.Contains("""Example: {"event":"answered","match":{"is":"Ask the database"}}""", guide);
        Assert.Contains("Raises: answered.", guide);
        Assert.DoesNotContain("step ", guide.Replace("step action", "", StringComparison.OrdinalIgnoreCase), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OutlineWritesHandlersInWords()
    {
        var services = Services();
        using var json = JsonDocument.Parse($$"""
            { {{Components}}, "states": [{ "id": "miss", "wait": true, "actions": [{ "do": "ask", "id": "q" }], "on": [
              { "event": "answered", "from": "q", "match": { "is": "Ask again later" }, "do": [{ "do": "ping", "id": "no" }] },
              { "event": "done", "from": "no", "go": "miss", "after": 300 }
            ], "states": [{ "id": "inner" }] }] }
            """);
        var board = Assert.IsType<ReadResult<BoardSpec>.Read>(services.GetRequiredService<BoardReader>().Read(json.RootElement)).Spec;
        var outline = services.GetRequiredService<BoardOutline>().Write(board).Replace("\r\n", "\n");

        Assert.Contains("- miss untitled, no camera of its own, waits, holding 1 state: ask id q\n", outline);
        Assert.Contains("    on answered from q is \"Ask again later\": ping id no\n", outline);
        Assert.Contains("    on done from no: go miss after 300ms\n", outline);
        Assert.Contains("  - inner untitled, no camera of its own\n", outline);
    }
}
