public abstract class ActionParams
{
    public Map Map { get; private set; }
    public TurnManager TurnManager { get; private set; }
    protected ActionParams(Map map, TurnManager turnManager)
    {
        Map = map;
        TurnManager = turnManager;
    }
}