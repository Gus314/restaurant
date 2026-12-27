public abstract class Entity
{
    public Position Position { get; set; }
    public Entity(Position position)
    {
        Position = position;
    }

    public abstract string Symbol { get; }
}