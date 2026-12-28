namespace TicTacToe;

internal sealed class MiniMoveSelector(TextWriter output) : IMoveSelector
{
    private const int winScore = 100;
    private const int twoInARowScore = 5;
    private const int maxDepth = 9;

    public class BoardTree
    {
        public Board Board { get; }
        public List<BoardTree> Children { get; } = new();
        public BoardTree? Parent { get; set; }

        public int Move { get; set; }

        public int Score { get; set; }

        public int Depth { get; set; }

        public BoardTree(Board board, int? move, int depth, BoardTree? parent = null)
        {
            Board = board;
            Move = move ?? -1;
            Depth = depth;
            Parent = parent;
        }
    }

    public int? ChooseMove(Board board)
    {
        int move = 0;
        var root = new BoardTree(board, null, 0);
        Descend(root, true, board.CurrentPlayer);
        // Pick the move with the highest score among the root's children
        var bestChild = root.Children.OrderByDescending(child => child.Score).FirstOrDefault();
        if (bestChild is not null)
        {
            move = bestChild.Move;
        }

        return move;
    }

    public int Descend(BoardTree tree, bool isMaximizingPlayer, Player aiPlayer,
        int alpha = int.MinValue, int beta = int.MaxValue)
    {
        if (tree.Depth == maxDepth || tree.Board.IsGameOver)
        {
            tree.Score = ScoreMove(tree.Board, aiPlayer, tree.Depth);
            return tree.Score;
        }

        var value = isMaximizingPlayer ? int.MinValue : int.MaxValue;

        foreach (var move in tree.Board.GetAvailableMoves())
        {
            var sampleBoard = tree.Board.Copy();
            if (sampleBoard.TryPlay(move))
            {
                var childTree = new BoardTree(sampleBoard, move, tree.Depth + 1, tree);
                tree.Children.Add(childTree);
                var childScore = Descend(childTree, !isMaximizingPlayer, aiPlayer, alpha, beta);
                tree.Score = isMaximizingPlayer ? Math.Max(value, childScore) :
                 Math.Min(value, childScore);
                value = tree.Score;

                if (isMaximizingPlayer)
                {
                    alpha = Math.Max(alpha, value);
                    if (alpha >= beta) break; // Beta cut-off
                }
                else
                {
                    beta = Math.Min(beta, value);
                    if (beta <= alpha) break; // Alpha cut-off
                }
            }
        }

        return tree.Score;
    }

    public int ScoreMove(Board board, Player aiPlayer, int depth)
    {
        var opponent = aiPlayer == Player.X ? Player.O : Player.X;

        var score = 0;
        if (board.Winner == aiPlayer)
        {
            score += winScore * (1 + maxDepth - depth);
            return score;
        }
        if (board.Winner == opponent)
        {
            score -= winScore * (1 + maxDepth - depth);
            return score;
        }


        score += twoInARowScore * TwoInARows(board, aiPlayer) * (1 + maxDepth - depth);
        score -= twoInARowScore * TwoInARows(board, opponent) * (1 + maxDepth - depth);

        return score;
    }

    private static readonly (int A, int B, int C)[] WinningLines =
    [
        (0, 1, 2), (3, 4, 5), (6, 7, 8), // rows
    (0, 3, 6), (1, 4, 7), (2, 5, 8), // cols
    (0, 4, 8), (2, 4, 6)             // diags
    ];

    public int TwoInARows(Board board, Player player)
    {
        var count = 0;
        foreach (var (a, b, c) in WinningLines)
        {
            var pCount = (board[a] == player ? 1 : 0)
                       + (board[b] == player ? 1 : 0)
                       + (board[c] == player ? 1 : 0);
            var emptyCount = (board[a] is null ? 1 : 0)
                           + (board[b] is null ? 1 : 0)
                           + (board[c] is null ? 1 : 0);

            if (pCount == 2 && emptyCount == 1) count++;
        }
        return count;
    }
}
