public class PlaceFactoryParams : ActionParams
{
    public PlaceFactoryParams(Map map, TurnManager turnManager, Position position) : base(map, turnManager)
    {
        Position = position;
    }

    public Position Position { get; }
}
