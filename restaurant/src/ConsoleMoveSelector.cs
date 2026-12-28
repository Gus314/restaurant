namespace TicTacToe;

internal sealed class ConsoleMoveSelector(TextReader input, TextWriter output) : IMoveSelector
{
    public int? ChooseMove(Board board)
    {
        while (true)
        {
            output.Write($"Player {board.CurrentPlayer}, choose a square (1-9): ");
            var line = input.ReadLine();
            if (line is null)
            {
                return null;
            }

            if (int.TryParse(line, out var square) && square is >= 1 and <= 9)
            {
                return square - 1;
            }

            output.WriteLine("Please enter a number from 1 to 9.");
        }
    }
}
