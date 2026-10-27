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

[JsonSerializable(typeof(HideSpec))]
internal sealed partial class TimelineJson : JsonSerializerContext;

/// <summary>Checks how kept effects fold across steps and within a step's timeline.</summary>
public sealed class StepTimelineTests
{
    private static StepActionCatalog Catalog()
    {
        var services = new ServiceCollection();

        services.AddAstraVisual();
        services.AddStepAction("hide", TimelineJson.Default.HideSpec, effects: new HideEffects());

        return services.BuildServiceProvider().GetRequiredService<StepActionCatalog>();
    }

    private static BoardSpec Board(params StepSpec[] steps)
    {
        return new BoardSpec { Components = [], Steps = steps };
    }

    [Fact]
    public void KeptEffectStaysUntilReplaced()
    {
        var board = Board(
            new StepSpec { Actions = [new HideSpec { Component = "a", Keep = true }] },
            new StepSpec(),
            new StepSpec { Actions = [new HideSpec { Component = "a", Hides = false }] },
            new StepSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, 1, 0).Single() is { Kept: true, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, 2, 0).Single() is { Kept: false, Effect: Hidden { Hides: false } });
        Assert.Empty(catalog.FindEffects(board, 3, 0));
    }

    [Fact]
    public void ActionsFoldInTheOrderTheyStart()
    {
        // The kept hide starts after the plain show, so it is the one still on in the next step.
        var board = Board(
            new StepSpec { Actions = [new HideSpec { Component = "a", Keep = true, After = 2000 }, new HideSpec { Component = "a", Hides = false }] },
            new StepSpec());
        var catalog = Catalog();

        Assert.True(catalog.FindEffects(board, 1, 0).Single() is { Kept: true, Effect: Hidden { Hides: true } });
        Assert.True(catalog.FindEffects(board, 0, 0).Single() is { Effect: Hidden { Hides: false } });
        Assert.True(catalog.FindEffects(board, 0, 2000).Last() is { Effect: Hidden { Hides: true } });
    }
}
