using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AstraVisual.Tests;

/// <summary>A membrane channel nested in a test component, which the guide explains by its own fields.</summary>
public sealed record Channel
{
    /// <summary>The channel's name.</summary>
    public required string Name { get; init; }

    /// <summary>Which way the channel lets ions through.</summary>
    public Flow Flow { get; init; }

    /// <summary>Where the channel sits, nested one record deeper.</summary>
    public Spot? Spot { get; init; }
}

/// <summary>A place on the membrane, nested two records deep.</summary>
public sealed record Spot
{
    /// <summary>How far along the membrane, from 0 to 1.</summary>
    public required double Along { get; init; }
}

/// <summary>A record that holds itself, which the guide stops explaining after a few records.</summary>
public sealed record Folder
{
    /// <summary>The folder's name.</summary>
    public string? Name { get; init; }

    /// <summary>The folders inside it.</summary>
    public IReadOnlyList<Folder>? Children { get; init; }
}

/// <summary>Which way a channel lets ions through.</summary>
public enum Flow
{
    /// <summary>Into the cell.</summary>
    Inward,

    /// <summary>Out of the cell.</summary>
    Outward,
}

/// <summary>A test component with nested records, a map and an enum.</summary>
public sealed record MembraneSpec : ComponentSpec
{
    /// <summary>The channels in the membrane.</summary>
    public required IReadOnlyList<Channel> Channels { get; init; }

    /// <summary>Labels by name.</summary>
    public IReadOnlyDictionary<string, string>? Labels { get; init; }

    /// <summary>Counts by name.</summary>
    public Dictionary<string, int>? Counts { get; init; }

    /// <summary>Channels by name.</summary>
    public IReadOnlyDictionary<string, Channel>? Named { get; init; }

    /// <summary>A tree of folders.</summary>
    public Folder? Root { get; init; }
}

/// <summary>Describes the test component and its nested channel.</summary>
public sealed class MembraneSpecDescriptor : SpecDescriptor<MembraneSpec>
{
    /// <summary>Describes the membrane.</summary>
    public MembraneSpecDescriptor()
    {
        Field(membrane => membrane.Channels, "The channels, in order.");
        For<Channel>()
            .Field(channel => channel.Name, "The channel's name, at most 20 characters.")
            .Field(channel => channel.Flow, "Which way ions go.");
        For<Spot>().Field(spot => spot.Along, "How far along the membrane, from 0 to 1.");
    }
}

/// <summary>The source generated JSON information for the test component.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(MembraneSpec))]
internal sealed partial class TestJson : JsonSerializerContext;

/// <summary>Checks that the guide explains nested records and maps, and that maps read.</summary>
public sealed class BoardGuideNestedTests
{
    private static ServiceProvider Services()
    {
        var services = new ServiceCollection();
        services.AddAstraVisual();
        services.AddComponent("membrane", TestJson.Default.MembraneSpec, descriptor: new MembraneSpecDescriptor());

        return services.BuildServiceProvider();
    }

    /// <summary>The guide lists a nested record's fields under the field that holds it, with their descriptions.</summary>
    [Fact]
    public void GuideExplainsNestedShapes()
    {
        var guide = Services().GetRequiredService<BoardGuide>().Write().Replace("\r\n", "\n");

        Assert.Contains("""- "channels" (a list, each an object with the fields below, required): The channels, in order.""", guide);
        Assert.Contains("""  - "name" (text, required): The channel's name, at most 20 characters.""", guide);
        Assert.Contains("""  - "flow" (one of inward, outward, optional): Which way ions go.""", guide);
        Assert.Contains("""  - "spot" (an object with the fields below, optional)""", guide);
        Assert.Contains("""    - "along" (a number, required): How far along the membrane, from 0 to 1.""", guide);
        Assert.Contains("""- "labels" (an object of text to text, optional)""", guide);
        Assert.Contains("""- "counts" (an object of text to a number, optional)""", guide);
        Assert.Contains("""- "named" (an object of text to an object with the fields below, optional)""", guide);
        Assert.Contains("""  - "children" (a list, each an object with the same fields as "root" above, optional)""", guide);
        Assert.DoesNotContain("Channel", guide);
        Assert.DoesNotContain("Folder", guide);
    }

    /// <summary>Maps of text and nested records read from JSON through the app's source generated context.</summary>
    [Fact]
    public void MapsAndNestedRecordsRead()
    {
        var registration = Services().GetRequiredService<ComponentCatalog>().All.Single();
        using var json = JsonDocument.Parse("""{ "type": "membrane", "id": "m", "channels": [{ "name": "k", "flow": "outward", "spot": { "along": 0.5 } }], "labels": { "k": "Potassium" }, "counts": { "k": 3 } }""");

        var read = Assert.IsType<ReadResult<ComponentSpec>.Read>(registration.Read(json.RootElement, ""));
        var membrane = Assert.IsType<MembraneSpec>(read.Spec);

        Assert.Equal("Potassium", membrane.Labels!["k"]);
        Assert.Equal(3, membrane.Counts!["k"]);
        Assert.Equal(Flow.Outward, membrane.Channels[0].Flow);
        Assert.Equal(0.5, membrane.Channels[0].Spot!.Along);
    }
}
