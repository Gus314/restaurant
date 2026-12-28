using TicTacToe;

namespace TicTacToe.Tests;

internal static class TestBoards
{
    internal static Board Play(params int[] moves)
    {
        var board = new Board();
        foreach (var move in moves)
        {
            if (!board.TryPlay(move))
            {
                throw new InvalidOperationException($"Could not play square {move + 1}.");
            }
        }

        return board;
    }

    internal static Board Draw() => Play(0, 1, 2, 4, 3, 5, 7, 6, 8);
}
