public class Puzzle01 : Puzzle
{
    readonly IEnumerable<int> sortedIDs;

    public Puzzle01() : base("01")
    {
        Dictionary<int, int> frequencies = [];
        foreach (var i in inputs.Select(int.Parse))
        {
            frequencies[i] = frequencies.GetValueOrDefault(i, 0) + 1;
        }
        sortedIDs = frequencies.OrderBy(f => f.Value).Select(f => f.Key);
    }

    public override void Part1()
    {
        Console.WriteLine(sortedIDs.TakeLast(3).Aggregate(1, (a,b) => a*b));

        // One-line solution - less readable
        // Console.WriteLine(new HashSet<string>(inputs).Select(k => new Tuple<string, int>(k, inputs.Count(i => i==k))).OrderBy(t => t.Item2).Select(t => int.Parse(t.Item1)).TakeLast(3).Aggregate(1, (a,b) => a*b));
    }

    public override void Part2()
    {
        Console.WriteLine(sortedIDs.Take(3).Aggregate(1, (a,b) => a*b));

        // One-line solution - less readable
        // Console.WriteLine(new HashSet<string>(inputs).Select(k => new Tuple<string, int>(k, inputs.Count(i => i==k))).OrderBy(t => t.Item2).Select(t => int.Parse(t.Item1)).Take(3).Aggregate(1, (a,b) => a*b));
    }
}