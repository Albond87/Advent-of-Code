public class Puzzle12 : Puzzle
{
    readonly Dictionary<char, char[][]> mundaneRooms;
    readonly Dictionary<char, char[][]> recursiveRooms;
    readonly int roomSize;

    public Puzzle12() : base("12")
    {   
        mundaneRooms = [];
        recursiveRooms = [];
        
        int i=0;
        while (i < inputs.Length)
        {
            char name = inputs[i][6];
            i += 2;
            List<char[]> recursiveList = [];
            while (inputs[i] != "")
            {
                recursiveList.Add(inputs[i++].ToArray());
            }
            i++;
            List<char[]> mundaneList = [];
            while (i<inputs.Length && inputs[i] != "")
            {
                mundaneList.Add(inputs[i++].ToArray());
            }
            i += 2;

            mundaneRooms[name] = mundaneList.ToArray();
            recursiveRooms[name] = recursiveList.ToArray();
        }

        roomSize = mundaneRooms.First().Value.Length;
    }

    // BFS for shortest paths through mundane rooms
    // First starts from the left side, then from the top side, then the bottom
    // to get the shortest path for each entrance/exit pair (bidirectional)
    Dictionary<char,long> GetShortestPathsThroughRoom(char[][] room)
    {
        Dictionary<char,long> shortestPaths = [];

        HashSet<(int,int)> unexplored = [(0, roomSize/2)];
        HashSet<(int,int)> explored = [];
        long steps = 0;
        char startSide = 'L';

        while (shortestPaths.Count != 6)
        {
            // Once fully explored, move onto the next starting edge
            // If any paths through the room are impossible record the distance as -1
            if (unexplored.Count == 0)
            {
                if (startSide == 'L')
                {
                    if (!shortestPaths.ContainsKey('J')) shortestPaths['J'] = -1;
                    if (!shortestPaths.ContainsKey('-')) shortestPaths['-'] = -1;
                    if (!shortestPaths.ContainsKey('7')) shortestPaths['7'] = -1;
                    unexplored = [(roomSize/2, 0)];
                    explored = [];
                    steps = 0;
                    startSide = 'U';
                }
                else if (startSide == 'U')
                {
                    if (!shortestPaths.ContainsKey('L')) shortestPaths['L'] = -1;
                    if (!shortestPaths.ContainsKey('|')) shortestPaths['|'] = -1;
                    unexplored = [(roomSize/2, roomSize-1)];
                    explored = [];
                    steps = 0;
                    startSide = 'D';
                }
                else if (startSide == 'D')
                {
                    if (!shortestPaths.ContainsKey('F')) shortestPaths['F'] = -1;
                }
            }
            HashSet<(int,int)> nextUnexplored = [];
            foreach (var pos in unexplored)
            {
                int x = pos.Item1;
                int y = pos.Item2;

                // Check if an edge has been reached and record the distance for that path
                if (startSide == 'L')
                {
                    if (x == roomSize-1) shortestPaths['-'] = steps+1;
                    else if (y == 0) shortestPaths['J'] = steps+1;
                    else if (y == roomSize-1) shortestPaths['7'] = steps+1;
                }
                else if (startSide == 'U')
                {
                    if (x == roomSize-1) shortestPaths['L'] = steps+1;
                    else if (y == roomSize-1) shortestPaths['|'] = steps+1;
                }
                else if (startSide == 'D')
                {
                    if (x == roomSize-1) shortestPaths['F'] = steps+1;
                }

                // Add adjacent tiles to be explored next
                if (x > 0 && room[y][x-1]=='.' && !explored.Contains((x-1,y)) && !unexplored.Contains((x-1,y))) nextUnexplored.Add((x-1,y));
                if (x < roomSize-1 && room[y][x+1]=='.' && !explored.Contains((x+1,y)) && !unexplored.Contains((x+1,y))) nextUnexplored.Add((x+1,y));
                if (y > 0 && room[y-1][x]=='.' && !explored.Contains((x,y-1)) && !unexplored.Contains((x,y-1))) nextUnexplored.Add((x,y-1));
                if (y < roomSize-1 && room[y+1][x]=='.' && !explored.Contains((x,y+1)) && !unexplored.Contains((x,y+1))) nextUnexplored.Add((x,y+1));
                explored.Add(pos);
            }

            unexplored = nextUnexplored;
            steps++;
        }
        return shortestPaths;
    }

    // Find the possible directions that can be travelled in and the distance of those paths
    // for a given room
    static Dictionary<char,long> GetPossibleDirections(char startDirection, Dictionary<char,long> pathLengths)
    {
        Dictionary<char, long> directions = [];
        if (startDirection == 'R')
        {
            if (pathLengths['J'] != -1) directions['U'] = pathLengths['J'];
            if (pathLengths['-'] != -1) directions['R'] = pathLengths['-'];
            if (pathLengths['7'] != -1) directions['D'] = pathLengths['7'];
        }
        else if (startDirection == 'L')
        {
            if (pathLengths['L'] != -1) directions['U'] = pathLengths['L'];
            if (pathLengths['-'] != -1) directions['L'] = pathLengths['-'];
            if (pathLengths['F'] != -1) directions['D'] = pathLengths['F'];
        }
        else if (startDirection == 'U')
        {
            if (pathLengths['7'] != -1) directions['L'] = pathLengths['7'];
            if (pathLengths['|'] != -1) directions['U'] = pathLengths['|'];
            if (pathLengths['F'] != -1) directions['R'] = pathLengths['F'];
        }
        else if (startDirection == 'D')
        {
            if (pathLengths['J'] != -1) directions['L'] = pathLengths['J'];
            if (pathLengths['|'] != -1) directions['D'] = pathLengths['|'];
            if (pathLengths['L'] != -1) directions['R'] = pathLengths['L'];
        }
        return directions;
    }

    // Dijkstra's algorithm for shortest paths through deployed rooms
    // First starts from the left side, then from the top side, then the bottom
    // to get the shortest path for each entrance/exit pair (bidirectional)
    Dictionary<char,long> GetShortestPathsThroughRecursiveRoom(char[][] room, Dictionary<char, Dictionary<char,long>> pathLengths)
    {
        Dictionary<char,long> shortestPaths = [];

        // Each state is identified by (x,y,direction)
        Dictionary<(int,int,char), long> unexplored = [];
        // Start on the middle of the left edge facing right
        unexplored[(0, roomSize/2, 'R')] = 0;
        HashSet<(int,int,char)> explored = [];
        char startSide = 'L';

        while (shortestPaths.Count != 6)
        {
            // Once fully explored, move onto the next starting edge
            // If any paths through the room are impossible record the distance as -1
            if (unexplored.Count == 0)
            {
                if (startSide == 'L')
                {
                    if (!shortestPaths.ContainsKey('J')) shortestPaths['J'] = -1;
                    if (!shortestPaths.ContainsKey('-')) shortestPaths['-'] = -1;
                    if (!shortestPaths.ContainsKey('7')) shortestPaths['7'] = -1;
                    unexplored[(roomSize/2, 0, 'D')] = 0;;
                    explored = [];
                    startSide = 'U';
                }
                else if (startSide == 'U')
                {
                    if (!shortestPaths.ContainsKey('L')) shortestPaths['L'] = -1;
                    if (!shortestPaths.ContainsKey('|')) shortestPaths['|'] = -1;
                    unexplored[(roomSize/2, roomSize-1, 'U')] = 0;
                    explored = [];
                    startSide = 'D';
                }
                else if (startSide == 'D')
                {
                    if (!shortestPaths.ContainsKey('F')) shortestPaths['F'] = -1;
                }
                continue;
            }

            // Get the node/state with the current shortest path
            var node = unexplored.MinBy(p => p.Value);
            var pos = node.Key;
            var steps = node.Value;

            int x = pos.Item1;
            int y = pos.Item2;
            char dir = pos.Item3;
            char currentRoom = room[y][x];

            var directions = GetPossibleDirections(dir, pathLengths[currentRoom]);

            foreach (var d in directions)
            {
                long newDist = steps + d.Value;
                (int,int,char) newState;

                // Check if an edge can be reached and record the distance for that path
                if (d.Key == 'R')
                {
                    if (x == roomSize-1)
                    {
                        if (startSide == 'L' && newDist < shortestPaths.GetValueOrDefault('-', newDist+1)) shortestPaths['-'] = newDist;
                        else if (startSide == 'U' && newDist < shortestPaths.GetValueOrDefault('L', newDist+1)) shortestPaths['L'] = newDist;
                        else if (startSide == 'D' && newDist < shortestPaths.GetValueOrDefault('F', newDist+1)) shortestPaths['F'] = newDist;
                        continue;
                    }
                    newState = (x+1,y,'R');
                }
                else if (d.Key == 'L' && x > 0) newState = (x-1,y,'L');
                else if (d.Key == 'U')
                {
                    if (y == 0)
                    {
                        if (startSide == 'L' && newDist < shortestPaths.GetValueOrDefault('J', newDist+1)) shortestPaths['J'] = newDist;
                        continue;
                    }
                    newState = (x,y-1,'U');
                }
                else if (d.Key == 'D')
                {
                    if (y == roomSize - 1)
                    {
                        if (startSide == 'L' && newDist < shortestPaths.GetValueOrDefault('7', newDist+1)) shortestPaths['7'] = newDist;
                        else if (startSide == 'U' && newDist < shortestPaths.GetValueOrDefault('|', newDist+1)) shortestPaths['|'] = newDist;
                        continue;
                    }
                    newState = (x,y+1,'D');
                }
                else continue;

                // Add reachable adjacent rooms to be explored next
                if (!explored.Contains(newState))
                {
                    if (unexplored.TryGetValue(newState, out long currentDist))
                    {
                        if (newDist < currentDist) unexplored[newState] = newDist;
                    }
                    else
                    {
                        unexplored[newState] = newDist;
                    }
                }
            }
            explored.Add(pos);
            unexplored.Remove(pos);
        }
        return shortestPaths;
    }

    public override void Part1()
    {
        Dictionary<char, Dictionary<char,long>> pathLengths = [];

        // Find the path lengths for each room in mundane mode
        foreach (var room in mundaneRooms)
        {
            pathLengths[room.Key] = GetShortestPathsThroughRoom(room.Value);
        }

        // Iterate through higher 'recursion' levels, each time using the path lengths from the previous level
        for (int recursion=0; recursion<8; recursion++)
        {
            Dictionary<char, Dictionary<char,long>> expandedPathLengths = [];
            foreach (var room in recursiveRooms)
            {
                expandedPathLengths[room.Key] = GetShortestPathsThroughRecursiveRoom(room.Value, pathLengths);
            }

            pathLengths = expandedPathLengths;
        }
        // At the top level, only the path through room T needs to be found
        var finalPathLengths = GetShortestPathsThroughRecursiveRoom(recursiveRooms['T'], pathLengths);
        Console.WriteLine(finalPathLengths['-'] - 1);
    }

    public override void Part2()
    {
        Console.WriteLine("All puzzles complete!");
    }
}