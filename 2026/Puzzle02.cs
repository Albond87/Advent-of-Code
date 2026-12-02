public class Puzzle02 : Puzzle
{
    readonly Dictionary<char, int> waypoints =  new() { 
        {'r', 0},
        {'o', 1},
        {'y', 2},
        {'g', 3},
        {'b', 4},
        {'v', 5}
    };
    public Puzzle02() : base("02") { }

    int DistBetweenWaypoints(int w1, char w2)
    {
        if (waypoints[w2]==w1)
        {
            return 6;
        }
        else
        {
            return (waypoints[w2] - w1 + 6) % 6;
        }
    }

    public override void Part1()
    {
        int distance = 0;
        int current = 0;

        foreach (char w in input)
        {
            distance += DistBetweenWaypoints(current, w);
            current = waypoints[w];
        }
        Console.WriteLine(distance);
    }

    public override void Part2()
    {
        string order = "rvbgyo";
        int distance = 0;
        int current = 0;
        foreach (char w in order)
        {
            int count = input.Count(i => i==w);
            if (count > 0)
            {
                distance += ((count-1) * 6) + DistBetweenWaypoints(current, w);
                current = waypoints[w];
            }
        }
        Console.WriteLine(distance);
    }
}