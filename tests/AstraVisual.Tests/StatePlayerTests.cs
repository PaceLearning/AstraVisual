using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AstraVisual.Tests;

/// <summary>
/// Checks the player's core without a renderer: which handlers hear an event, where Next, Back and a go lead, which
/// states a move enters, the path a jump builds, and the picture worked out from a path and its events.
/// </summary>
public sealed class StatePlayerTests
{
    private static ServiceProvider Services()
    {
        var services = new ServiceCollection();

        services.AddAstraVisual();
        services.AddComponent("block", GraphJson.Default.BlockSpec);
        services.AddStepAction<AskSpec, AskView>("ask", GraphJson.Default.AskSpec, new Size(200, 100), raises: [typeof(Answered)], reportsDone: true);
        services.AddStepAction("ping", GraphJson.Default.PingSpec);
        services.AddStepAction("hide", TimelineJson.Default.HideSpec, effects: new HideEffects());
        services.AddEvent<Answered, AnsweredMatch>("answered", GraphJson.Default.AnsweredMatch, validator: new AnsweredMatchValidator(), descriptor: new AnsweredDescriptor());

        return services.BuildServiceProvider();
    }

    // The example board of the design, built in code: a question that holds Next, a reaction that re-enters its state
    // when its shake is done, a detour the board's own handler opens, and a nested state that goes back out of it.
    private static BoardSpec Example()
    {
        return new BoardSpec
        {
            Components = [new BlockSpec { Id = "app" }, new BlockSpec { Id = "cache" }, new BlockSpec { Id = "database" }],
            On = [new HandlerSpec { Event = "clicked", From = "database", Go = "about-disks" }],
            States =
            [
                new StateSpec
                {
                    Id = "ask",
                    Wait = true,
                    On =
                    [
                        new HandlerSpec { Event = "clicked", From = "cache", Go = "cache-first" },
                        new HandlerSpec { Event = "clicked", From = "app", Do = [new PingSpec { Id = "nudge" }] },
                    ],
                },
                new StateSpec { Id = "cache-first", Actions = [new HideSpec { Component = "app" }] },
                new StateSpec
                {
                    Id = "miss",
                    Wait = true,
                    Actions = [new AskSpec { Id = "q" }],
                    On =
                    [
                        new HandlerSpec { Event = "answered", From = "q", Match = new AnsweredMatch { Is = "Ask again later" }, Do = [new HideSpec { Id = "no", Component = "cache", After = 300 }] },
                        new HandlerSpec { Event = "done", From = "no", Go = "miss" },
                        new HandlerSpec { Event = "answered", From = "q", Match = new AnsweredMatch { IsNot = "Ask again later" }, Go = "load" },
                    ],
                },
                new StateSpec { Id = "load" },
                new StateSpec
                {
                    Id = "about-disks",
                    Actions = [new HideSpec { Component = "app" }],
                    States =
                    [
                        new StateSpec { Id = "disk-1", Actions = [new HideSpec { Component = "database", Keep = true }] },
                        new StateSpec { Id = "disk-2", On = [new HandlerSpec { Event = "next", Go = "back" }] },
                    ],
                },
            ],
        };
    }

    private static IReadOnlyList<Visit> Path(params string[] states)
    {
        return [.. states.Select(state => new Visit(state, []))];
    }

    [Fact]
    public void EveryFittingHandlerFiresNearestFirst()
    {
        var events = Services().GetRequiredService<EventCatalog>();
        var board = Example();

        // The database click is heard only by the board; the cache click only by ask's first handler.
        Assert.Equal(["on[0]"], events.Hear(board, "ask", new Clicked { Source = "database" }).Select(fired => fired.Path));
        Assert.Equal(["states[0].on[0]"], events.Hear(board, "ask", new Clicked { Source = "cache" }).Select(fired => fired.Path));
        // The board's handler is heard in every state, and a click nobody listens for fires nothing.
        Assert.Equal(["on[0]"], events.Hear(board, "load", new Clicked { Source = "database" }).Select(fired => fired.Path));
        Assert.Empty(events.Hear(board, "load", new Clicked { Source = "cache" }));
        // Both answered handlers fit the right answer when the match says so; only the first fits the wrong one.
        Assert.Equal(["states[2].on[2]"], events.Hear(board, "miss", new Answered("Ask the database") { Source = "q" }).Select(fired => fired.Path));
        Assert.Equal(["states[2].on[0]"], events.Hear(board, "miss", new Answered("Ask again later") { Source = "q" }).Select(fired => fired.Path));
        // An answer from another question is nobody's.
        Assert.Empty(events.Hear(board, "miss", new Answered("Ask the database") { Source = "other" }));
    }

    [Fact]
    public void AHandlerForAComponentHearsAClickOnItsPart()
    {
        var events = Services().GetRequiredService<EventCatalog>();
        var board = new BoardSpec
        {
            Components = [new BlockSpec { Id = "cell" }],
            States = [new StateSpec { Id = "only", On = [new HandlerSpec { Event = "clicked", From = "cell", Go = "end" }, new HandlerSpec { Event = "clicked", From = "cell#nucleus", Go = "end" }] }],
        };

        Assert.Equal(["states[0].on[0]", "states[0].on[1]"], events.Hear(board, "only", new Clicked { Source = "cell#nucleus" }).Select(fired => fired.Path));
        Assert.Equal(["states[0].on[0]"], events.Hear(board, "only", new Clicked { Source = "cell" }).Select(fired => fired.Path));
    }

    [Fact]
    public void AJumpBuildsTheDefaultOrderWithNoEvents()
    {
        var board = Example();

        Assert.Equal(["ask", "cache-first", "miss"], StatePath.Jump(board, "miss").Select(visit => visit.State));
        Assert.All(StatePath.Jump(board, "disk-2"), visit => Assert.Empty(visit.Events));
        Assert.Equal(["ask", "cache-first", "miss", "load", "disk-1", "disk-2"], StatePath.Jump(board, "disk-2").Select(visit => visit.State));
        // A parent is never current, so a jump to it lands on its first child, as a go does; a name that isn't on the
        // board, or a state's path when it has an id, goes nowhere.
        Assert.Equal(["ask", "cache-first", "miss", "load", "disk-1"], StatePath.Jump(board, "about-disks").Select(visit => visit.State));
        Assert.Empty(StatePath.Jump(board, "states[2]"));
        Assert.Empty(StatePath.Jump(board, "nowhere"));
        Assert.Empty(StatePath.Jump(board, null));
    }

    [Fact]
    public void AGoLeadsWhereItSays()
    {
        var board = Example();
        var path = Path("ask", "cache-first");

        Assert.Equal(["ask", "cache-first", "miss"], StatePath.Go(board, path, "next")!.Select(visit => visit.State));
        Assert.Equal(["ask"], StatePath.Go(board, path, "back")!.Select(visit => visit.State));
        Assert.Equal(["ask", "cache-first", "load"], StatePath.Go(board, path, "load")!.Select(visit => visit.State));
        // A go to a parent lands on its first child, and a state can be entered again.
        Assert.Equal(["ask", "cache-first", "disk-1"], StatePath.Go(board, path, "about-disks")!.Select(visit => visit.State));
        Assert.Equal(["ask", "cache-first", "cache-first"], StatePath.Go(board, path, "cache-first")!.Select(visit => visit.State));
        // Nothing moves on end, past the last state, back from nowhere, or to a state that isn't there.
        Assert.Null(StatePath.Go(board, path, "end"));
        Assert.Null(StatePath.Go(board, Path("ask", "disk-2"), "next"));
        Assert.Null(StatePath.Go(board, [], "back"));
        Assert.Null(StatePath.Go(board, path, "nowhere"));
        Assert.Null(StatePath.Following(board, "disk-2"));
        Assert.Equal("disk-1", StatePath.Following(board, "load"));
    }

    [Fact]
    public void EnteringAStateEntersTheParentsItWasNotInside()
    {
        var board = Example();

        // The detour's parent is entered with its first child, and not again for the second.
        Assert.Equal(["about-disks", "disk-1"], StatePath.Entered(board, Path("load", "disk-1")));
        Assert.Equal(["disk-2"], StatePath.Entered(board, Path("load", "disk-1", "disk-2")));
        // A jump straight into the second child enters the parent too, and a state entered again enters only itself.
        Assert.Equal(["about-disks", "disk-2"], StatePath.Entered(board, Path("load", "disk-2")));
        Assert.Equal(["miss"], StatePath.Entered(board, Path("miss", "miss")));
        Assert.Equal(["ask"], StatePath.Entered(board, Path("ask")));
        Assert.Empty(StatePath.Entered(board, []));
    }

    [Fact]
    public void AHandlersActionsPlayFromTheEventsTime()
    {
        var board = Example();
        var events = Services().GetRequiredService<EventCatalog>();
        var answered = new Answered("Ask again later") { Source = "q" };
        var path = new List<Visit> { new("ask", []), new("miss", [new RaisedEvent(answered, 2000, events.Hear(board, "miss", answered))]) };
        var playing = StatePath.Playing(board, path, 1);

        // The question starts with the state; the shake starts 300 ms after the answer, 2300 ms into the state.
        Assert.Equal(["states[2].actions[0]", "states[2].on[0].do[0]"], playing.Select(each => each.Path));
        Assert.Equal([0, 2300], playing.Select(each => each.Starts));
        Assert.Equal(2000, playing[1].Since);
    }

    [Fact]
    public void AParentsActionsAreCarriedWhenItWasEnteredBefore()
    {
        var board = Example();

        // The parent's hide starts with disk-1, plays on from the start in disk-2, and doesn't play once the detour is left.
        Assert.Equal(["states[4].actions[0]", "states[4].states[0].actions[0]"], StatePath.Playing(board, Path("load", "disk-1"), 1).Select(each => each.Path));
        Assert.False(StatePath.Playing(board, Path("load", "disk-1"), 1)[0].Carried);
        Assert.True(StatePath.Playing(board, Path("load", "disk-1", "disk-2"), 2)[0].Carried);
        // A jump straight to disk-2 enters the parent with it, so its actions aren't carried.
        Assert.False(StatePath.Playing(board, Path("load", "disk-2"), 1)[0].Carried);
        Assert.Empty(StatePath.Playing(board, Path("nowhere"), 0));
    }

    [Fact]
    public void ThePictureFollowsThePathAndItsEvents()
    {
        var services = Services();
        var catalog = services.GetRequiredService<StepActionCatalog>();
        var events = services.GetRequiredService<EventCatalog>();
        var board = Example();
        var answered = new Answered("Ask again later") { Source = "q" };
        IReadOnlyList<Visit> path = [new("ask", []), new("cache-first", []), new("miss", [new RaisedEvent(answered, 2000, events.Hear(board, "miss", answered))])];

        // Before the answer's shake starts there is nothing on; from 2300 ms the cache is hidden.
        Assert.Empty(catalog.FindEffects(board, path, 2299));
        Assert.True(catalog.FindEffects(board, path, 2300).Single() is { Id: "cache", Kept: false, Effect: Hidden { Hides: true } });
        // The handler's effect belongs to its state, so it ends when the state is left, even into the same state again.
        Assert.Empty(catalog.FindEffects(board, [.. path, new Visit("miss", [])], 5000));
        // The effect of an earlier state on the path ends too, unless kept: cache-first's hide is gone, disk-1's stays.
        Assert.Empty(catalog.FindEffects(board, Path("ask", "cache-first", "miss"), 0));
        Assert.True(catalog.FindEffects(board, Path("load", "disk-1", "disk-2"), 0).Single(applied => applied.Id == "database") is { Kept: true });
        // A path through the detour and back out keeps disk-1's hide but not the parent's.
        Assert.Equal(["database"], catalog.FindEffects(board, Path("ask", "disk-1", "disk-2", "ask"), 0).Select(applied => applied.Id));
        // A jump gives the same picture as the path the default order builds.
        Assert.Equal(catalog.FindEffects(board, "disk-2", 0), catalog.FindEffects(board, StatePath.Jump(board, "disk-2"), 0));
    }
}
