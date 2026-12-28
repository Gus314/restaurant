public class PlaceFactory : ActionRequest
{
    public PlaceFactory() : base(Place)
    {
    }

    public static bool Place(ActionParams actionParams)
    {
        if (!(actionParams is PlaceFactoryParams))
            return false;

        var placeFactoryParams = (PlaceFactoryParams)actionParams;
        if (!CanPlace(placeFactoryParams.Map, placeFactoryParams.Position))
            return false;

        placeFactoryParams.Map.PlaceEntity(
            placeFactoryParams.Position,
            new Factory(placeFactoryParams.Position, placeFactoryParams.TurnManager.CurrentTurn.CurrentPlayer));
        return true;
    }

    private static bool CanPlace(Map map, Position pos)
    {
        // Factory is 3x3
        var x = pos.X;
        var y = pos.Y;
        for (int i = x - 1; i <= x + 1; i++)
        {
            for (int j = y - 1; j <= y + 1; j++)
            {
                if (!map.IsFree(new Position(i, j)))
                    return false;
            }
        }


        // Factory must be at least 6 tiles away from the centre of another factory
        for (int i = 0; i < Map.width; i++)
        {
            for (int j = 0; j < Map.height; j++)
            {
                var entity = map.GetEntity(new Position(i, j));
                if (entity is Factory)
                {
                    var dx = i - x;
                    var dy = j - y;
                    if (Math.Abs(dx) + Math.Abs(dy) < 6) // 6 tiles away
                        return false;
                }
            }
        }

        return true;
    }
}