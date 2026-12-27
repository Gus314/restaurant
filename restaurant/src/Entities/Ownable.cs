public abstract class Ownable : Entity
{
    public Player Owner { get; set; }

    public Ownable(Position position, Player owner) : base(position)
    {
        Owner = owner;
    }
}