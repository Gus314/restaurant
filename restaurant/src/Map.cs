public class Map
{
    private Entity[,] grid;

    private const int width = 48;
    private const int height = 48;

    public Map()
    {
        grid = new Entity[width, height];
    }

    public void Display()
    {
        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (grid[j, i] != null)
                    Console.Write(grid[j, i].Symbol);
                else
                    Console.Write(".");
            }
            Console.WriteLine();
        }
    }
}