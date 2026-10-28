using System.ComponentModel;
using ModelContextProtocol.Server;

namespace AstraVisual.Sample;

/// <summary>
/// The sample's own MCP tool, beside the library's board tools: playing a state of the live board on every open page,
/// since presenting is the sample's, not the library's. Only a demo.
/// </summary>
/// <remarks>Builds the tool over <paramref name="live"/>.</remarks>
[McpServerToolType]
public sealed class LiveTools(LiveBoard live)
{
    private readonly LiveBoard _live = live;

    /// <summary>Plays a state on every open page.</summary>
    [McpServerTool(Name = "play_state"), Description("Plays one state of the live board on every open page of the sample app, moving the camera there, or shows the whole board. It shows the state as the lesson is written, as if the reader had pressed Next to reach it.")]
    public string PlayState([Description("The state to play: its id, or for a state without one its place such as states[2] or states[1].states[0]; null for the whole board. A state with states inside it plays its first.")] string? state)
    {
        var board = _live.Board;
        var order = board is null ? [] : StateOrder.Find(board);
        var playing = state is null ? null : order.FirstOrDefault(ordered => ordered.Name == state) ?? order.FirstOrDefault(ordered => ordered.Parents.Any(parent => (parent.Spec.Id ?? parent.Path) == state));

        if (state is not null && order.Count == 0)
            return $"There is no state '{state}'. The board has no states.";

        if (state is not null && playing is null)
            return $"There is no state '{state}'. The states to play are: {string.Join(", ", order.Select(ordered => ordered.Name))}.";

        _live.Play(playing?.Name, null);

        return playing is null ? "The whole board shows." : $"State {playing.Name} is playing.";
    }
}
