namespace TicTacToe;

internal static class Program
{
    private static void Main()
    {
        new Game(Console.In, Console.Out).Run();
    }
}
