public abstract class Puzzle(string day)
{
    protected string input = File.ReadAllText(@"Inputs/input" + day + ".txt").Replace("\r","");
    protected string[] inputs = File.ReadAllLines(@"Inputs/input" + day + ".txt");

    public abstract void Part1();

    public abstract void Part2();

    // Utility function useful for debugging
    protected static void PrintList(IEnumerable<int> list)
    {
        Console.Write(list.First());
        foreach(var el in list.Skip(1))
        {
            Console.Write("," + el);
        }
        Console.WriteLine();
    }
}