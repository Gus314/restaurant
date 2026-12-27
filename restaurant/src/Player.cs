public class Player
{
    public int Water { get; set; }
    public int Metal { get; set; }
    public int Factories { get; set; }

    public string Name { get; }

    public Player(string name, int n)
    {
        Name = name;
        Water = n * 150;
        Metal = n * 150;
        Factories = n;
    }
}