using TicTacToe;
using Xunit;

namespace TicTacToe.Tests;

public sealed class BoardTests
{
    [Fact]
    public void NewBoardHasNineEmptySquaresAndStartsWithX()
    {
        var board = new Board();

        Assert.Equal(Player.X, board.CurrentPlayer);
        Assert.Equal(Enumerable.Range(0, 9), board.GetAvailableMoves());
        Assert.All(Enumerable.Range(0, 9), position => Assert.Null(board[position]));
        Assert.Null(board.Winner);
        Assert.False(board.IsFull);
        Assert.False(board.IsGameOver);
    }

    [Fact]
    public void PlayingAlternatesPlayersAndRemovesOnlyTheChosenSquare()
    {
        var board = new Board();

        Assert.True(board.TryPlay(0));
        Assert.Equal(Player.X, board[0]);
        Assert.Equal(Player.O, board.CurrentPlayer);
        Assert.True(board.TryPlay(8));
        Assert.Equal(Player.O, board[8]);
        Assert.Equal(Player.X, board.CurrentPlayer);
        Assert.Equal(Enumerable.Range(1, 7), board.GetAvailableMoves());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(9)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void InvalidPositionDoesNotChangeTheBoard(int position)
    {
        var board = new Board();

        Assert.False(board.TryPlay(position));
        Assert.Equal(Player.X, board.CurrentPlayer);
        Assert.Equal(Enumerable.Range(0, 9), board.GetAvailableMoves());
    }

    [Fact]
    public void OccupiedPositionDoesNotChangeTheBoardOrTheTurn()
    {
        var board = TestBoards.Play(4);

        Assert.False(board.TryPlay(4));
        Assert.Equal(Player.X, board[4]);
        Assert.Equal(Player.O, board.CurrentPlayer);
        Assert.DoesNotContain(4, board.GetAvailableMoves());
    }

    [Theory]
    [InlineData(0, 1, 2, 3, 4, 7)]
    [InlineData(3, 4, 5, 0, 1, 6)]
    [InlineData(6, 7, 8, 0, 1, 3)]
    [InlineData(0, 3, 6, 1, 2, 4)]
    [InlineData(1, 4, 7, 0, 2, 3)]
    [InlineData(2, 5, 8, 0, 1, 3)]
    [InlineData(0, 4, 8, 1, 2, 3)]
    [InlineData(2, 4, 6, 0, 1, 3)]
    public void EveryWinningLineIsDetectedForEitherPlayer(
        int first, int second, int third, int otherFirst, int otherSecond, int otherThird)
    {
        var xBoard = TestBoards.Play(first, otherFirst, second, otherSecond, third);
        var oBoard = TestBoards.Play(otherFirst, first, otherSecond, second, otherThird, third);

        Assert.Equal(Player.X, xBoard.Winner);
        Assert.Equal(Player.O, oBoard.Winner);
        Assert.True(xBoard.IsGameOver);
        Assert.True(oBoard.IsGameOver);
        Assert.False(xBoard.IsFull);
        Assert.False(oBoard.IsFull);
    }

    [Fact]
    public void GameOverBoardRejectsFurtherMoves()
    {
        var board = TestBoards.Play(0, 3, 1, 4, 2);

        Assert.False(board.TryPlay(8));
        Assert.Null(board[8]);
        Assert.Equal(Player.O, board.CurrentPlayer);
    }

    [Fact]
    public void FullBoardWithoutAWinIsADraw()
    {
        var board = TestBoards.Draw();

        Assert.True(board.IsFull);
        Assert.True(board.IsGameOver);
        Assert.Null(board.Winner);
        Assert.Empty(board.GetAvailableMoves());
        Assert.False(board.TryPlay(0));
    }

    [Fact]
    public void LastSquareCanStillWin()
    {
        var board = TestBoards.Play(0, 1, 2, 3, 6, 5, 8, 7, 4);

        Assert.True(board.IsFull);
        Assert.True(board.IsGameOver);
        Assert.Equal(Player.X, board.Winner);
    }

    [Fact]
    public void CopyPreservesStateWithoutSharingSquaresOrTurn()
    {
        var original = TestBoards.Play(0, 4);
        var copy = original.Copy();

        Assert.Equal(Player.X, copy.CurrentPlayer);
        Assert.Equal(Player.X, copy[0]);
        Assert.Equal(Player.O, copy[4]);
        Assert.Equal(original.GetAvailableMoves(), copy.GetAvailableMoves());
        Assert.True(copy.TryPlay(8));
        Assert.Null(original[8]);
        Assert.Equal(Player.X, original.CurrentPlayer);
        Assert.Equal(Player.O, copy.CurrentPlayer);
        Assert.True(original.TryPlay(2));
        Assert.Null(copy[2]);
    }

    [Fact]
    public void CopyPreservesAnEndedGame()
    {
        var original = TestBoards.Play(0, 3, 1, 4, 2);
        var copy = original.Copy();

        Assert.Equal(Player.X, copy.Winner);
        Assert.True(copy.IsGameOver);
        Assert.False(copy.TryPlay(8));
    }
}
