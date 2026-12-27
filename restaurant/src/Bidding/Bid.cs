public class Bid
{
    public int Amount { get; }
    public Player Owner { get; }

    public Bid(int amount, Player owner)
    {
        Amount = amount;
        Owner = owner;
    }
}