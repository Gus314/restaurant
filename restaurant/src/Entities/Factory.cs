public class Factory : Ownable
{
    public Factory(Position position, Player owner) : base(position, owner)
    {
    }

    public override string Symbol => "F";
}