public class Puzzle06 : Puzzle
{
    readonly Dictionary<int,HashSet<int>> connections;
    readonly List<List<int>> grid;
    readonly int[] id1Coords, id2Coords, id3Coords, id2026Coords;

    public Puzzle06() : base("06")
    {
        connections = [];
        id1Coords = [];
        id2Coords = [];
        id3Coords = [];
        id2026Coords = [];

        // Create dictionary of which IDs every ID is connected to
        foreach (var line in inputs)
        {
            int id = int.Parse(line.Split('-')[0]);
            foreach (var connected in line.Split('-')[1].Split(',').Select(int.Parse))
            {
                if (!connections.ContainsKey(id)) connections[id] = [];
                if (!connections.ContainsKey(connected)) connections[connected] = [];
                connections[id].Add(connected);
                connections[connected].Add(id);
            }
        }

        // Find a corner ID (only 2 neighbours)
        int corner = connections.First(c=>c.Value.Count==2).Key;
        
        // Plot the corner in an empty grid
        grid = [[corner]];
        HashSet<int> added = [corner];

        // Fill in the grid moving diagonally
        int size = 1000;
        int diagonal = 1;
        while (diagonal <= size*2)
        {
            for (int y=0; y<=diagonal; y++)
            {
                int x = diagonal-y;
                // Skip coordinates outside the grid
                if (x>size || y>size) continue;
                if (y == 0)
                {
                    // Find ID on the top edge (<4 neighbours) connected to the previous edge ID
                    grid[y].Add(connections.First(c => !added.Contains(c.Key) && c.Value.Contains(grid[0][x-1]) && c.Value.Count < 4).Key);
                    // If the corner has been found record the size of the grid
                    if (connections[grid[y][x]].Count == 2) size = x;
                }
                else if (x == 0)
                {
                    // Find ID on the left edge (<4 neighbours) connected to the previous edge ID
                    grid.Add([connections.First(c => !added.Contains(c.Key) && c.Value.Contains(grid[y-1][0]) && c.Value.Count < 4).Key]);
                }
                else
                {
                    // Find ID connected to the two diagonally adjacent IDs from the previous diagonal
                    grid[y].Add(connections.First(c => !added.Contains(c.Key) && c.Value.Contains(grid[y][x-1]) && c.Value.Contains(grid[y-1][x])).Key);
                }
                added.Add(grid[y][x]);
                // Record coordinates of important IDs for part 2
                if (grid[y][x] == 1) id1Coords = [x,y];
                else if (grid[y][x] == 2) id2Coords = [x,y];
                else if (grid[y][x] == 3) id3Coords = [x,y];
                else if (grid[y][x] == 2026) id2026Coords = [x,y];
            }
            diagonal++;
        }
    }

    public override void Part1()
    {
        Console.WriteLine(grid[grid.Count/2][grid.Count/2]);
    }

    public override void Part2()
    {
        Console.WriteLine("Part 2 solved by hand");
    }
}