namespace TicTacToe;

internal interface IMoveSelector
{
    int? ChooseMove(Board board);
}
