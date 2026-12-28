using TicTacToe;
using Xunit;

namespace TicTacToe.Tests;

public sealed class ConsoleMoveSelectorTests
{
    [Theory]
    [InlineData("1", 0)]
    [InlineData(" 5 ", 4)]
    [InlineData("9", 8)]
    public void ConvertsDisplayedSquaresToBoardPositions(string input, int position)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();
        var selector = new ConsoleMoveSelector(reader, writer);

        Assert.Equal(position, selector.ChooseMove(new Board()));
        Assert.Contains("Player X, choose a square (1-9): ", writer.ToString());
    }

    [Fact]
    public void RetriesInvalidInputWithoutConsumingTheNextValidMove()
    {
        using var reader = new StringReader(string.Join(Environment.NewLine, "", "abc", "0", "10", "3"));
        using var writer = new StringWriter();
        var selector = new ConsoleMoveSelector(reader, writer);

        Assert.Equal(2, selector.ChooseMove(new Board()));
        Assert.Equal(4, writer.ToString().Split("Please enter a number from 1 to 9.").Length - 1);
    }

    [Fact]
    public void ReturnsNullOnEndOfInput()
    {
        using var reader = new StringReader("");
        using var writer = new StringWriter();
        var selector = new ConsoleMoveSelector(reader, writer);

        Assert.Null(selector.ChooseMove(new Board()));
        Assert.DoesNotContain("Please enter", writer.ToString());
    }

    [Fact]
    public void PromptsForTheCurrentPlayer()
    {
        using var reader = new StringReader("2");
        using var writer = new StringWriter();
        var selector = new ConsoleMoveSelector(reader, writer);

        Assert.Equal(1, selector.ChooseMove(TestBoards.Play(0)));
        Assert.Contains("Player O, choose", writer.ToString());
    }
}
