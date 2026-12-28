public class PlacingPhase
{

    private TurnManager turnManager;

    public PlacingPhase(TurnManager turnManager)
    {
        this.turnManager = turnManager;
    }

    public void ProcessPlacement(PlaceFactoryParams request)
    {
        PlaceFactory.Place(request);
        turnManager.NextTurn();
    }
}