namespace TicTacToe;

internal sealed class Game(TextReader input, TextWriter output)
{
    public void Run()
    {
        output.WriteLine("Tic-Tac-Toe");
        output.WriteLine("Enter a number from 1 to 9 to choose a square.");

        while (true)
        {
            output.WriteLine();
            output.WriteLine("1. Play against another person");
            output.WriteLine("2. Play against the computer");
            output.WriteLine("3. Watch two computers play");
            output.WriteLine("4. Play as O against a computer");
            var mode = ReadChoice("Choose a mode (1-4): ", "1", "2", "3", "4");
            if (mode is null)
            {
                return;
            }

            var board = new Board();
            var xSelector = mode is "3" or "4"
                ? ChooseComputer(Player.X)
                : new ConsoleMoveSelector(input, output);
            if (xSelector is null)
            {
                return;
            }

            var oSelector = mode is "2" or "3"
                ? ChooseComputer(Player.O)
                : new ConsoleMoveSelector(input, output);
            if (oSelector is null)
            {
                return;
            }

            while (!board.IsGameOver)
            {
                PrintBoard(board);
                var player = board.CurrentPlayer;
                var selector = player == Player.X ? xSelector : oSelector;
                var move = selector.ChooseMove(board);
                if (move is null)
                {
                    return;
                }

                if (!board.TryPlay(move.Value))
                {
                    output.WriteLine("That square is already taken. Choose another.");
                }
            }

            PrintBoard(board);
            var winner = board.Winner;
            output.WriteLine(winner is null ? "It's a draw!" : $"Player {winner} wins!");

            var replay = ReadChoice("Play again? (y/n): ", "y", "n");
            if (replay != "y")
            {
                return;
            }
        }
    }

    private IMoveSelector? ChooseComputer(Player player)
    {
        output.WriteLine($"Computer strategies for {player}:");
        output.WriteLine("1. Random");
        output.WriteLine("2. First available square");
        output.WriteLine("3. Mini");
        var strategy = ReadChoice($"Choose a strategy for {player} (1, 2 or 3): ", "1", "2", "3");

        return strategy switch
        {
            "1" => new RandomComputerMoveSelector(output),
            "2" => new FirstAvailableComputerMoveSelector(output),
            "3" => new MiniMoveSelector(output),
            _ => null
        };
    }

    private string? ReadChoice(string prompt, params string[] choices)
    {
        while (true)
        {
            output.Write(prompt);
            var line = input.ReadLine();
            if (line is null)
            {
                return null;
            }

            var choice = line.Trim().ToLowerInvariant();
            if (choices.Contains(choice))
            {
                return choice;
            }

            output.WriteLine($"Please enter {string.Join(" or ", choices)}.");
        }
    }

    private void PrintBoard(Board board)
    {
        output.WriteLine();
        for (var row = 0; row < 3; row++)
        {
            var cells = new string[3];
            for (var column = 0; column < 3; column++)
            {
                var position = row * 3 + column;
                cells[column] = board[position]?.ToString() ?? (position + 1).ToString();
            }

            output.WriteLine($" {string.Join(" | ", cells)}");
            if (row < 2)
            {
                output.WriteLine("---+---+---");
            }
        }

        output.WriteLine();
    }
}
