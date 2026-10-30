using Xunit;

namespace AstraVisual.Tests;

/// <summary>
/// Checks where a path leaves the board, as a player shows it: the state's place in the default order, its title and
/// notes, whether it waits, and the board's own ended flag.
/// </summary>
public sealed class StatePositionTests
{
    // A board with two plain states, the first holding Next and the second with notes for the presenter.
    private static BoardSpec Board()
    {
        return new BoardSpec
        {
            Title = "Caches",
            Components = [],
            States =
            [
                new StateSpec { Id = "ask", Title = "Ask", Wait = true },
                new StateSpec { Id = "load", Title = "Load", Notes = "Say why the cache misses" },
            ],
        };
    }

    private static IReadOnlyList<Visit> Path(params string[] states)
    {
        return [.. states.Select(state => new Visit(state, []))];
    }

    [Fact]
    public void AnEmptyPathShowsTheWholeBoard()
    {
        var position = StatePath.Where(Board(), [], false);

        Assert.Equal(0, position.Index);
        Assert.Equal(2, position.Count);
        Assert.Equal("Caches", position.Title);
        Assert.Null(position.Notes);
        Assert.False(position.Ended);
        Assert.False(position.Waiting);
    }

    [Fact]
    public void APathEndingOnAStateGivesItsPlaceTitleAndNotes()
    {
        var position = StatePath.Where(Board(), Path("ask", "load"), false);

        Assert.Equal(2, position.Index);
        Assert.Equal(2, position.Count);
        Assert.Equal("Load", position.Title);
        Assert.Equal("Say why the cache misses", position.Notes);
    }

    [Fact]
    public void AStateWithoutAnIdIsFoundByItsPath()
    {
        var board = new BoardSpec { Title = "Plain", Components = [], States = [new StateSpec { Title = "One" }, new StateSpec { Title = "Two" }] };
        var position = StatePath.Where(board, Path("states[0]", "states[1]"), false);

        Assert.Equal(2, position.Index);
        Assert.Equal("Two", position.Title);
    }

    [Fact]
    public void WaitingFollowsTheStatesWait()
    {
        Assert.True(StatePath.Where(Board(), Path("ask"), false).Waiting);
        Assert.False(StatePath.Where(Board(), Path("ask", "load"), false).Waiting);
    }

    [Fact]
    public void EndedIsTheBoardsOwnFlag()
    {
        var path = Path("ask", "load");

        Assert.True(StatePath.Where(Board(), path, true).Ended);
        Assert.False(StatePath.Where(Board(), path, false).Ended);
    }

    [Fact]
    public void AParentsChildrenAreTheStopsNotTheParent()
    {
        var board = new BoardSpec
        {
            Title = "Disks",
            Components = [],
            States = [new StateSpec { Id = "about-disks", Title = "About disks", States = [new StateSpec { Id = "disk-1", Title = "Disk 1" }, new StateSpec { Id = "disk-2", Title = "Disk 2" }] }],
        };
        var position = StatePath.Where(board, Path("disk-1", "disk-2"), false);

        Assert.Equal(2, position.Count);
        Assert.Equal(2, position.Index);
        Assert.Equal("Disk 2", position.Title);
        Assert.Equal(1, StatePath.Where(board, Path("disk-1"), false).Index);
    }

    [Fact]
    public void AStateThatIsNotOnTheBoardShowsTheWholeBoard()
    {
        var position = StatePath.Where(Board(), Path("ask", "nowhere"), false);

        Assert.Equal(0, position.Index);
        Assert.Equal(2, position.Count);
        Assert.Equal("Caches", position.Title);
        Assert.Null(position.Notes);
        Assert.False(position.Waiting);
    }
}
