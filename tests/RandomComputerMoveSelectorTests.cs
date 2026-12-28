using TicTacToe;
using Xunit;

namespace TicTacToe.Tests;

public sealed class RandomComputerMoveSelectorTests
{
    [Fact]
    public void ChoosesFromTheAvailableSquaresWithTheSuppliedRandomSource()
    {
        using var writer = new StringWriter();
        var board = TestBoards.Play(0, 3, 8);
        var available = board.GetAvailableMoves().ToArray();
        var random = new Random(42);
        var expected = available[random.Next(available.Length)];
        var selector = new RandomComputerMoveSelector(writer, new Random(42));

        var move = selector.ChooseMove(board);
        var actual = Assert.IsType<int>(move);

        Assert.Equal(expected, move);
        Assert.Contains(actual, available);
        Assert.Contains($"Computer O (Random) chooses square {actual + 1}.", writer.ToString());
        Assert.Null(board[actual]);
    }

    [Fact]
    public void ChoosesTheLastRemainingSquare()
    {
        using var writer = new StringWriter();
        var selector = new RandomComputerMoveSelector(writer, new Random(42));
        var board = TestBoards.Play(0, 1, 2, 4, 3, 5, 7, 6);

        Assert.Equal(8, selector.ChooseMove(board));
    }

    [Fact]
    public void ReturnsNullAndDoesNotAnnounceAMoveWhenNoSquareIsAvailable()
    {
        using var writer = new StringWriter();
        var selector = new RandomComputerMoveSelector(writer);

        Assert.Null(selector.ChooseMove(TestBoards.Draw()));
        Assert.Equal("", writer.ToString());
    }
}
