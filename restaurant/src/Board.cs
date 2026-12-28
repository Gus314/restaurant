namespace TicTacToe;

internal sealed class Board
{
    private static readonly int[][] WinningLines =
    [
        [0, 1, 2], [3, 4, 5], [6, 7, 8],
        [0, 3, 6], [1, 4, 7], [2, 5, 8],
        [0, 4, 8], [2, 4, 6]
    ];

    private readonly Player?[] squares = new Player?[9];

    public Player CurrentPlayer { get; private set; } = Player.X;

    public Player? this[int position] => squares[position];

    public Player? Winner
    {
        get
        {
            foreach (var line in WinningLines)
            {
                var player = squares[line[0]];
                if (player is not null &&
                    player == squares[line[1]] &&
                    player == squares[line[2]])
                {
                    return player;
                }
            }

            return null;
        }
    }

    public bool IsFull => Array.TrueForAll(squares, square => square is not null);

    public bool IsGameOver => Winner is not null || IsFull;

    public IEnumerable<int> GetAvailableMoves()
    {
        for (var position = 0; position < squares.Length; position++)
        {
            if (squares[position] is null)
            {
                yield return position;
            }
        }
    }

    public bool TryPlay(int position)
    {
        if (position is < 0 or >= 9 || IsGameOver || squares[position] is not null)
        {
            return false;
        }

        squares[position] = CurrentPlayer;
        CurrentPlayer = CurrentPlayer == Player.X ? Player.O : Player.X;
        return true;
    }

    public Board Copy()
    {
        var copy = new Board { CurrentPlayer = CurrentPlayer };
        Array.Copy(squares, copy.squares, squares.Length);
        return copy;
    }
}
