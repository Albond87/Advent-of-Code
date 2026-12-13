public class Puzzle10 : Puzzle
{
    List<List<int[]>> regions;
    Dictionary<(int,int), int> distancesFromShelter = [];
    readonly int[][] moves = [[0,1], [1,0], [0,-1], [-1,0]];

    public Puzzle10() : base("10")
    {
        regions = [];

        for (int y=0; y<inputs.Length; y++)
        {
            List<int[]> robots = [];
            for (int x=0; x<inputs[y].Length; x++)
            {
                if (inputs[y][x] == '@') robots.Add([x,y]);
                if (inputs[y][x] == 'S') FindAllDistanceToShelter([x,y]);
            }
            if (robots.Count > 0) regions.Add(robots);
        }
    }

    // Find the distance from every empty space to the nearest shelter using BFS
    void FindAllDistanceToShelter(int[] shelterPos)
    {
        int distance = 1;
        HashSet<string> unexplored = [shelterPos[0]+","+shelterPos[1]];
        HashSet<string> explored = [];

        distancesFromShelter[(shelterPos[0], shelterPos[1])] = 0;

        while (unexplored.Count > 0)
        {
            HashSet<string> nextUnexplored = [];
            foreach (var pos in unexplored)
            {
                var ints = pos.Split(',').Select(int.Parse);
                int x = ints.First();
                int y = ints.Last();
                // Explore in each direction
                foreach (var move in moves)
                {
                    int dx = move[0];
                    int dy = move[1];
                    if (!explored.Contains((x+dx)+","+(y+dy)) && !unexplored.Contains((x+dx)+","+(y+dy)))
                    {
                        if (inputs[y+dy][x+dx] != '#')
                        {
                            nextUnexplored.Add((x+dx)+","+(y+dy));
                            distancesFromShelter[(x+dx,y+dy)] = distance;
                        }
                    }
                }
                explored.Add(pos);
            }
            unexplored = nextUnexplored;
            distance++;
        }
    }

    // Get the heuristic value for A* - the maximum distance of any position to a shelter
    int GetHeuristic(List<int[]> positions)
    {
        return positions.Max(p => distancesFromShelter[(p[0], p[1])]);
    }

    // A* search for the quickest way to move every robot to a shelter simultaneously
    int GetMinBroadcastInstructions(List<int[]> startPositions)
    {
        PriorityQueue<List<int[]>, int> unexplored = new(); 
        unexplored.Enqueue(startPositions, GetHeuristic(startPositions));
        HashSet<string> explored = [];

        while (unexplored.Count > 0)
        {
            unexplored.TryDequeue(out List<int[]>? positions, out int priority);
            if (positions == null) return 0;
            int instructions = priority - GetHeuristic(positions) + 1;

            // Try moving every robot in each direction
            foreach (var move in moves)
            {
                int dx = move[0];
                int dy = move[1];
                bool canMove = false;
                bool allShelter = true;
                List<int[]> newPositions = [];
                foreach (var p in positions)
                {
                    char newTile = inputs[p[1]+dy][p[0]+dx];
                    if (newTile != '#')
                    {
                        canMove = true;
                        newPositions.Add([p[0]+dx,p[1]+dy]);
                    }
                    else
                    {
                        newPositions.Add(p);
                        newTile = inputs[p[1]][p[0]];
                    }
                    if (newTile != 'S') allShelter = false;
                }
                // If the move means all robots are at a shelter, the shortest path has been found
                if (allShelter) return instructions;
                // Only add a new state to explore if any robots can move in that direction
                if (canMove)
                {
                    string newKey = string.Concat(newPositions.Select(r=>r[0]+","+r[1]+"|"));
                    if (!explored.Contains(newKey)) 
                    {
                        unexplored.Enqueue(newPositions, instructions + GetHeuristic(newPositions));
                    }
                }
            }
            explored.Add(string.Concat(positions.Select(r=>r[0]+","+r[1]+"|")));
        }
        return 0;
    }

    public override void Part1()
    {
        long product = 1;
        foreach (var robots in regions)
        {
            product *= robots.Sum(r=>distancesFromShelter[(r[0],r[1])]);
        }
        Console.WriteLine(product);
    }

    public override void Part2()
    {
        long product = 1;
        foreach (var robots in regions)
        {
            product *= GetMinBroadcastInstructions(robots);
        }
        Console.WriteLine(product);
    }
}