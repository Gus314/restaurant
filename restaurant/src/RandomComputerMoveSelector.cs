namespace TicTacToe;

internal sealed class RandomComputerMoveSelector(TextWriter output, Random? random = null) : IMoveSelector
{
    public int? ChooseMove(Board board)
    {
        var moves = board.GetAvailableMoves().ToArray();
        if (moves.Length == 0)
        {
            return null;
        }

        var move = moves[(random ?? Random.Shared).Next(moves.Length)];
        output.WriteLine($"Computer {board.CurrentPlayer} (Random) chooses square {move + 1}.");
        return move;
    }
}
