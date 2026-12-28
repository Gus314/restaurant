public class Map
{
    private Entity[,] grid;

    public Entity GetEntity(Position pos)
    {
        if (pos.X < 0 || pos.X >= width || pos.Y < 0 || pos.Y >= height)
            return null;
        return grid[pos.X, pos.Y];
    }

    public const int width = 48;
    public const int height = 48;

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

    public bool IsFree(Position pos)
    {
        return pos.X >= 0 && pos.X < width && pos.Y >= 0 && pos.Y < height && grid[pos.X, pos.Y] == null;
    }

    public bool PlaceEntity(Position pos, Entity entity)
    {
        if (!IsFree(pos))
            return false;

        grid[pos.X, pos.Y] = entity;

        // Ensure positions remain in sync.
        if (entity.Position != pos)
            entity.Position = pos;

        return true;
    }
}