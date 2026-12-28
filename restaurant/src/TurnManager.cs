public class TurnManager
{
    public Turn CurrentTurn { get; set; }
    private Player playerOne;
    private Player playerTwo;

    public Phases CurrentPhase { get; private set; }

    private int n;

    public TurnManager(Player playerOne, Player playerTwo, int n)
    {
        this.playerOne = playerOne;
        this.playerTwo = playerTwo;
        this.n = n;
        CurrentTurn = new Turn(1, playerOne);
        CurrentPhase = Phases.Bidding;
    }

    public void NextTurn()
    {
        if (CurrentPhase == Phases.Bidding)
            CurrentPhase = Phases.Placing;
        else if (CurrentPhase == Phases.Placing && CurrentTurn.Number >= (2 * n) + 1)
            CurrentPhase = Phases.Main;

        CurrentTurn.Number++;
        CurrentTurn = new Turn(CurrentTurn.Number, CurrentTurn.CurrentPlayer == playerOne ? playerTwo : playerOne);
    }

    public void NextTurn(Player nextPlayer)
    {
        CurrentTurn.Number++;
        CurrentTurn = new Turn(CurrentTurn.Number, nextPlayer);
    }
}