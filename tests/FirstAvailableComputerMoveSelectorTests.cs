using TicTacToe;
using Xunit;

namespace TicTacToe.Tests;

public sealed class FirstAvailableComputerMoveSelectorTests
{
    [Fact]
    public void ChoosesTheFirstEmptySquare()
    {
        using var writer = new StringWriter();
        var selector = new FirstAvailableComputerMoveSelector(writer);
        var board = TestBoards.Play(0, 1, 3);

        Assert.Equal(2, selector.ChooseMove(board));
        Assert.Contains("Computer O (First available) chooses square 3.", writer.ToString());
        Assert.Null(board[2]);
    }

    [Fact]
    public void ChoosesZeroOnAnEmptyBoard()
    {
        using var writer = new StringWriter();
        var selector = new FirstAvailableComputerMoveSelector(writer);

        Assert.Equal(0, selector.ChooseMove(new Board()));
        Assert.Contains("Computer X (First available) chooses square 1.", writer.ToString());
    }

    [Fact]
    public void ReturnsNullAndDoesNotAnnounceAMoveWhenNoSquareIsAvailable()
    {
        using var writer = new StringWriter();
        var selector = new FirstAvailableComputerMoveSelector(writer);

        Assert.Null(selector.ChooseMove(TestBoards.Draw()));
        Assert.Equal("", writer.ToString());
    }
}
