using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AstraVisual.Tests;

/// <summary>A test action that hides one component, or shows it again.</summary>
public sealed record HideSpec : StepActionSpec
{
    /// <summary>The component to hide.</summary>
    public required string Component { get; init; }

    /// <summary>Whether it hides the component rather than showing it.</summary>
    public bool Hides { get; init; } = true;
}

/// <summary>Applies <see cref="Hidden"/> to the hide action's component.</summary>
public sealed class HideEffects : StepEffects<HideSpec>
{
    /// <summary>Marks the component the action hides.</summary>
    public HideEffects()
    {
        Applies(hide => hide.Component, hide => new Hidden(hide.Hides));
    }
}

/// <summary>Marks the hide action's component as the one it points at, so deleting the component deletes the action.</summary>
public sealed class HideReferences : SpecReferences<HideSpec>
{
    /// <summary>Points at the component the action hides.</summary>
    public HideReferences()
    {
        IdIn(hide => hide.Component);
    }
}

[JsonSerializable(typeof(HideSpec))]
internal sealed partial class TimelineJson : JsonSerializerContext;

/// <summary>Checks how kept effects fold across states in the default order and within a state's timeline.</summary>
public sealed class StateTimelineTests
{
    private static StepActionCatalog Catalog()
    {
        var services = new ServiceCollection();

        services.AddAstraVisual();
        services.AddStepAction("hide", TimelineJson.Default.HideSpec, effects: new HideEffects());

        return services.BuildServiceProvider().GetRequiredService<StepActionCatalog>();
    }

    private static BoardSpec Board(params StateSpec[] states)
    {
        return new BoardSpec { Components = [], States = states };
    }

    [Fact]
    public void KeptEffectStaysUntilReplaced()
    {
        var board = Board(
            new StateSpec { Actions = [new HideSpec { Component = "a", Keep = true }] },
            new StateSpec(),
            new StateSpec { Actions = [new HideSpec { Component = "a", Hides = false }] },
            new StateSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, "states[1]", 0).Single() is { Kept: true, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, "states[2]", 0).Single() is { Kept: false, Effect: Hidden { Hides: false } });
        Assert.Empty(catalog.FindEffects(board, "states[3]", 0));
    }

    [Fact]
    public void ActionsFoldInTheOrderTheyStart()
    {
        // The kept hide starts after the plain show, so it is the one still on in the next state.
        var board = Board(
            new StateSpec { Actions = [new HideSpec { Component = "a", Keep = true, After = 2000 }, new HideSpec { Component = "a", Hides = false }] },
            new StateSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, "states[1]", 0).Single() is { Kept: true, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, "states[0]", 0).Single() is { Effect: Hidden { Hides: false } });
        Assert.True(catalog.FindEffects(board, "states[0]", 2000).Last() is { Effect: Hidden { Hides: true } });
    }

    [Fact]
    public void StatesAreFoundByIdOrPath()
    {
        // A state with an id is known by it; one without is known by its path.
        var board = Board(
            new StateSpec { Id = "start", Actions = [new HideSpec { Component = "a", Keep = true }] },
            new StateSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, "start", 0).Single() is { Kept: false, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, "states[1]", 0).Single() is { Kept: true, Effect: Hidden { Hides: true } });
        Assert.Empty(catalog.FindEffects(board, "states[0]", 0));
    }

    [Fact]
    public void ParentActionsLastAcrossItsChildren()
    {
        // The parent's hide plays in both of its children without keep, and ends once the board leaves the parent. The
        // parent's own name plays its first child, as entering it does.
        var board = Board(
            new StateSpec { Actions = [new HideSpec { Component = "a" }], States = [new StateSpec(), new StateSpec()] },
            new StateSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, "states[0].states[0]", 0).Single() is { Kept: false, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, "states[0].states[1]", 0).Single() is { Kept: false, Effect: Hidden { Hides: true } });
        Assert.Empty(catalog.FindEffects(board, "states[1]", 0));
        Assert.Equal(catalog.FindEffects(board, "states[0].states[0]", 0), catalog.FindEffects(board, "states[0]", 0));
    }
}
