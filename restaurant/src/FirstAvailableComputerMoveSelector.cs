namespace TicTacToe;

internal sealed class FirstAvailableComputerMoveSelector(TextWriter output) : IMoveSelector
{
    public int? ChooseMove(Board board)
    {
        var move = board.GetAvailableMoves().Cast<int?>().FirstOrDefault();
        if (move is not null)
        {
            output.WriteLine($"Computer {board.CurrentPlayer} (First available) chooses square {move.Value + 1}.");
        }

        return move;
    }
}
