public class Turn
{
    public int Number { get; set; }
    public bool IsDay => (Number % 50) < 30;

    public Player CurrentPlayer { get; private set; }

    public Turn(int number, Player currentPlayer)
    {
        Number = number;
        CurrentPlayer = currentPlayer;
    }
}