using System.ComponentModel;
using ModelContextProtocol.Server;

namespace AstraVisual.Sample;

/// <summary>
/// The sample's own MCP tool, beside the library's board tools: playing a step of the live board on every open page,
/// since presenting is the sample's, not the library's. Only a demo.
/// </summary>
/// <remarks>Builds the tool over <paramref name="live"/>.</remarks>
[McpServerToolType]
public sealed class LiveTools(LiveBoard live)
{
    private readonly LiveBoard _live = live;

    /// <summary>Plays a step on every open page.</summary>
    [McpServerTool(Name = "play_step"), Description("Plays one step of the live board on every open page of the sample app, moving the camera there, or shows the whole board.")]
    public string PlayStep([Description("The step to play, counting from 0, or null for the whole board.")] int? step)
    {
        var count = _live.Board?.Steps?.Count ?? 0;

        if (step is { } index && (index < 0 || index >= count))
            return $"There is no step {index}. The board has {count} steps, counted from 0.";

        _live.Play(step, null);

        return step is null ? "The whole board shows." : $"Step {step} is playing.";
    }
}
