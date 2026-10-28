using System.Text.Json;
using AstraVisual.Mcp;

namespace AstraVisual.Sample;

/// <summary>
/// The board every open app page shows, held on the server so the sample's MCP server can change it while people watch.
/// It is the sample's board store, with the one board <see cref="Id"/>, so the library's tools read and save it, and a
/// board they save is drawn piece by piece. Only a demo: the library leaves where boards live to the app.
/// </summary>
/// <remarks>
/// Builds the live board, starting from the demo board, checked with <paramref name="checker"/>. A board the AI hands over
/// is drawn piece by piece, with <paramref name="components"/> telling lines and strokes apart and
/// <paramref name="deleter"/> taking out what isn't drawn yet.
/// </remarks>
public sealed class LiveBoard(BoardChecker checker, ComponentCatalog components, BoardDeleter deleter) : IBoardStore
{
    /// <summary>The id of the one board the sample keeps.</summary>
    public const string Id = "live";

    // How long each new piece waits before the next one, and how many frames a pen stroke is traced in.
    private static readonly TimeSpan PiecePause = TimeSpan.FromMilliseconds(350);
    private static readonly TimeSpan TracePause = TimeSpan.FromMilliseconds(25);
    private const int TraceFrames = 16;

    private readonly BoardChecker _checker = checker;
    private readonly ComponentCatalog _components = components;
    private readonly BoardDeleter _deleter = deleter;

    // Counts every change, so a drawing in progress stops when anything else changes the board.
    private int _version;

    /// <summary>The board on show, the demo board until someone changes it, or null if the demo board doesn't check.</summary>
    public BoardSpec? Board { get; private set; } = (Check(checker, DemoBoard.Json) as ReadResult<BoardSpec>.Read)?.Spec;

    /// <summary>
    /// The name of the state playing, its id or, without one, its path such as <c>states[2]</c>, or null while the whole
    /// board shows.
    /// </summary>
    public string? State { get; private set; }

    /// <summary>Whether anyone changed the board since the server started, so a page knows it may bring back its own saved board.</summary>
    public bool Touched { get; private set; }

    /// <summary>
    /// Raised after the board or the state changes, with whoever changed it, so a page can leave out its own changes, and
    /// whether it carries on the change before it, as each piece of a drawing in progress does after the first.
    /// </summary>
    public event Action<object?, bool>? Changed;

    /// <summary>Shows <paramref name="board"/> on every page at once, as changed by <paramref name="by"/>.</summary>
    public void Show(BoardSpec board, object? by)
    {
        Touched = true;

        // A page handing back the board it was just given would otherwise bounce it between pages for ever.
        if (ReferenceEquals(board, Board))
            return;

        _version++;
        Board = board;
        // A state the new board no longer has falls back to the whole board.
        State = State is not null && StateOrder.Find(board, State) is not null ? State : null;
        Changed?.Invoke(by, false);
    }

    /// <summary>
    /// Draws <paramref name="board"/> on every page the way a person would: what it takes away or changes goes first, then
    /// each new piece appears in turn, boxes before the lines between them and pen strokes traced as they were drawn.
    /// Finishes when the whole board shows, or as soon as anything else changes the board.
    /// </summary>
    public async Task Draw(BoardSpec board)
    {
        var shown = Board?.Components.Select(component => component.Id).ToHashSet(StringComparer.Ordinal) ?? [];
        var fresh = board.Components.Where(component => !shown.Contains(component.Id)).OrderBy(component => _components.Find(component) switch
        {
            { } registration when registration.FindLine(component) is not null => 1,
            { } registration when registration.FindStroke(component) is not null => 2,
            _ => 0,
        }).ToList();

        Show(fresh.Count == 0 ? board : _deleter.Delete(board, fresh.Select(component => component.Id)), null);

        var version = _version;

        for (var i = 0; i < fresh.Count; i++)
        {
            await Task.Delay(PiecePause);

            var later = fresh.Skip(i + 1).Select(component => component.Id).ToList();
            var frame = later.Count == 0 ? board : _deleter.Delete(board, later);
            var piece = fresh[i];
            var registration = _components.Find(piece);
            var points = registration?.FindStroke(piece) ?? [];

            // A pen stroke grows along its points before it shows whole.
            for (var part = 1; part < TraceFrames && points.Count > 1 && registration is not null; part++)
            {
                var traced = registration.Repoint(piece, [.. points.Take(Math.Max(1, points.Count * part / TraceFrames))]) ?? piece;

                if (version != _version)
                    return;

                Board = frame with { Components = [.. frame.Components.Select(component => component.Id == piece.Id ? traced : component)] };
                Changed?.Invoke(null, true);
                await Task.Delay(TracePause);
            }

            if (version != _version)
                return;

            Board = frame;
            Changed?.Invoke(null, true);
        }
    }

    /// <summary>
    /// Plays the state named <paramref name="state"/> on every page, or the whole board when it is null, as changed by
    /// <paramref name="by"/>.
    /// </summary>
    public void Play(string? state, object? by)
    {
        if (state == State)
            return;

        State = state;
        Changed?.Invoke(by, false);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<BoardEntry>> ListAsync(CancellationToken cancellation)
    {
        return Task.FromResult<IReadOnlyList<BoardEntry>>([new BoardEntry(Id, Board?.Title)]);
    }

    /// <inheritdoc/>
    public Task<BoardSpec?> GetAsync(string id, CancellationToken cancellation)
    {
        return Task.FromResult(id == Id ? Board : null);
    }

    /// <summary>Draws <paramref name="board"/> on every open page, piece by piece, when it is the live board.</summary>
    public async Task<bool> SaveAsync(string id, BoardSpec board, CancellationToken cancellation)
    {
        if (id != Id)
            return false;

        await Draw(board);

        return true;
    }

    /// <summary>The live board can't be deleted, so this always gives back false.</summary>
    public Task<bool> DeleteAsync(string id, CancellationToken cancellation)
    {
        return Task.FromResult(false);
    }

    /// <summary>Reads and checks a board written as JSON text, giving back what is wrong when it doesn't read.</summary>
    public ReadResult<BoardSpec> Check(string json)
    {
        return Check(_checker, json);
    }

    private static ReadResult<BoardSpec> Check(BoardChecker checker, string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);

            return checker.Check(document.RootElement);
        }
        catch (JsonException exception)
        {
            return ReadResult<BoardSpec>.Fail("", exception.Message);
        }
    }
}
