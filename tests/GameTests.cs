using TicTacToe;
using Xunit;

namespace TicTacToe.Tests;

public sealed class GameTests
{
    [Fact]
    public void TwoHumansCanPlayAndXCanWin()
    {
        var output = Run("1", "1", "4", "2", "5", "3", "n");

        Assert.Contains("Tic-Tac-Toe", output);
        Assert.Contains(" 1 | 2 | 3", output);
        Assert.Contains("---+---+---", output);
        Assert.Contains("Player X, choose", output);
        Assert.Contains("Player O, choose", output);
        Assert.Contains(" X | X | X", output);
        Assert.Contains("Player X wins!", output);
        Assert.DoesNotContain("Computer", output);
    }

    [Fact]
    public void TwoHumansCanPlayAndOCanWin()
    {
        var output = Run("1", "1", "4", "2", "5", "9", "6", "n");

        Assert.Contains(" O | O | O", output);
        Assert.Contains("Player O wins!", output);
    }

    [Fact]
    public void TwoHumansCanDraw()
    {
        var output = Run("1", "1", "2", "3", "5", "4", "6", "8", "7", "9", "n");

        Assert.Contains(" X | O | X", output);
        Assert.Contains("It's a draw!", output);
        Assert.DoesNotContain("wins!", output);
    }

    [Fact]
    public void InvalidModeSquareAndOccupiedSquareAreRetried()
    {
        var output = Run("invalid", "1", "0", "10", "abc", "1", "1", "4", "2", "5", "3", "n");

        Assert.Contains("Please enter 1 or 2 or 3 or 4.", output);
        Assert.Equal(3, output.Split("Please enter a number from 1 to 9.").Length - 1);
        Assert.Contains("That square is already taken. Choose another.", output);
        Assert.Contains("Player X wins!", output);
    }

    [Fact]
    public void InvalidReplayChoiceIsRetriedAndYesStartsAFreshBoard()
    {
        var output = Run("1", "1", "4", "2", "5", "3", "maybe", " Y ", "1", "1", "4", "2", "5", "3", "n");

        Assert.Contains("Please enter y or n.", output);
        Assert.Equal(2, output.Split(" 1 | 2 | 3").Length - 1);
        Assert.Equal(2, output.Split("Player X wins!").Length - 1);
    }

    [Fact]
    public void HumanXCanPlayAgainstASelectedComputerO()
    {
        var output = Run("2", "bad", "2", "1", "3", "5", "9", "n");

        Assert.Contains("Computer strategies for O:", output);
        Assert.DoesNotContain("Computer strategies for X:", output);
        Assert.Contains("Please enter 1 or 2.", output);
        Assert.Contains("Computer O (First available) chooses square 2.", output);
        Assert.Contains("Player X wins!", output);
    }

    [Fact]
    public void HumanOCanPlayAgainstASelectedComputerX()
    {
        var output = Run("4", "2", "5", "3", "7", "n");

        Assert.Contains("Computer strategies for X:", output);
        Assert.DoesNotContain("Computer strategies for O:", output);
        Assert.Contains("Computer X (First available) chooses square 1.", output);
        Assert.Contains("Player O wins!", output);
    }

    [Theory]
    [InlineData("1", "2", "Random", "First available")]
    [InlineData("2", "1", "First available", "Random")]
    [InlineData("2", "2", "First available", "First available")]
    [InlineData("1", "1", "Random", "Random")]
    public void TwoComputersCanUseIndependentStrategies(string x, string o, string xStrategy, string oStrategy)
    {
        var output = Run("3", x, o, "n");

        Assert.Contains("Computer strategies for X:", output);
        Assert.Contains("Computer strategies for O:", output);
        Assert.Contains($"Computer X ({xStrategy}) chooses square", output);
        Assert.Contains($"Computer O ({oStrategy}) chooses square", output);
        Assert.DoesNotContain("Player X, choose", output);
        Assert.DoesNotContain("Player O, choose", output);
        Assert.True(output.Contains("wins!") || output.Contains("It's a draw!"), output);

        var moves = System.Text.RegularExpressions.Regex.Matches(
            output, @"Computer ([XO]) \([^)]+\) chooses square ([1-9])\.");
        Assert.InRange(moves.Count, 5, 9);
        Assert.Equal(moves.Count, moves.Select(move => move.Groups[2].Value).Distinct().Count());
        Assert.All(moves.Select((move, index) => (move, index)), entry =>
            Assert.Equal(entry.index % 2 == 0 ? "X" : "O", entry.move.Groups[1].Value));
    }

    [Fact]
    public void TwoFirstAvailableComputersPlayDeterministically()
    {
        var output = Run("3", "2", "2", "n");

        Assert.Contains("Computer X (First available) chooses square 1.", output);
        Assert.Contains("Computer O (First available) chooses square 2.", output);
        Assert.Contains("Computer X (First available) chooses square 7.", output);
        Assert.Contains("Player X wins!", output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("3")]
    [InlineData("3\n2")]
    [InlineData("1\n1")]
    [InlineData("3\n2\n2\n")]
    public void EndOfInputStopsWithoutAnInfiniteLoop(string input)
    {
        var output = RunInput(input);

        Assert.Contains("Tic-Tac-Toe", output);
        if (input == "3\n2\n2\n")
        {
            Assert.Contains("Player X wins!", output);
        }
        else
        {
            Assert.DoesNotContain("wins!", output);
        }
    }

    private static string Run(params string[] lines) =>
        RunInput(string.Join(Environment.NewLine, lines) + Environment.NewLine);

    private static string RunInput(string input)
    {
        using var reader = new StringReader(input);
        using var writer = new StringWriter();
        new Game(reader, writer).Run();
        return writer.ToString();
    }
}
