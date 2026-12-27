public class Light : Robot
{
    public Light(Position position, Player owner) : base(position, owner)
    {
    }

    public override string Symbol => "L";
}