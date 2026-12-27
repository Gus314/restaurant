public class Lichen : Ownable
{
    public Lichen(Position position, Player owner) : base(position, owner)
    {
    }

    public override string Symbol => "~";
}