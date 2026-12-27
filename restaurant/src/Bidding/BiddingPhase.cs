public class BiddingPhase
{
    public Player Run(Bid first, Bid second)
    {
        var absFirst = Math.Abs(first.Amount);
        var absSecond = Math.Abs(second.Amount);

        Player winner = absFirst >= absSecond ? first.Owner : second.Owner;
        var winningBid = absFirst >= absSecond ? first.Amount : second.Amount;
        Player loser = absFirst >= absSecond ? second.Owner : first.Owner;

        Player starter = winningBid > 0 ? winner : loser;

        Console.WriteLine($"Winner: {winner.Name}");
        Console.WriteLine($"Winning Bid: {winningBid}");
        Console.WriteLine($"Starter: {starter.Name}");

        starter.Metal -= Math.Abs(winningBid);
        starter.Water -= Math.Abs(winningBid);

        return starter;
    }
}