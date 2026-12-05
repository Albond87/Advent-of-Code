public class Puzzle05 : Puzzle
{
    readonly string[] buttons;
    HashSet<int> numbers;

    public Puzzle05() : base("05")
    {
        buttons = input.Split(' ').Select(i => i[1..^1]).ToArray();
        numbers = [0];
    }

    static int ConvertToOctal(int value)
    {
        if (value == 0) return 0;
        // Find the biggest power of 8 which fits into the value
        int maxPower = (int)Math.Floor(Math.Log(value, 8));
        string octal = "";

        // Calculate the column values from left to right
        for (int p = (int)Math.Pow(8, maxPower); p>0; p /= 8)
        {
            int columnVal = value/p;
            octal += columnVal.ToString();
            value -= columnVal*p;
        }

        return int.Parse(octal);
    }

    static int PressButton(int value, string button)
    {
        if (button == "bksp")
        {
            return value < 10 ? 0 : int.Parse(value.ToString()[.. ^1]);
        }
        if (button == "oct")
        {
            return ConvertToOctal(value);
        }
        if (button[0] == '/')
        {
            return value / int.Parse(button[1..]);
        }
        if (button[0] == '*')
        {
            return value * int.Parse(button[1..]);
        }
        if (button.Length > 3 && button[1..3] == "->")
        {
            return int.Parse(value.ToString().Replace(button[0], button[3]));
        }

        return value == 0 ? int.Parse(button) : int.Parse(value.ToString() + button);
    }

    // Depth-first search for numbers reachable from the initial value
    void GetAllPossibleNumbers(int value, int maxDepth, int depth=0)
    {
        if (depth==maxDepth) return;
        foreach (var b in buttons)
        {
            int newNumber = PressButton(value, b);
            numbers.Add(newNumber);
            GetAllPossibleNumbers(newNumber, maxDepth, depth+1);
        }
    }

    public override void Part1()
    {
        GetAllPossibleNumbers(0, 3);
        Console.WriteLine(numbers.Sum());
    }

    public override void Part2()
    {
        numbers = [];
        HashSet<int> unexplored = [0];

        // Breadth-first search for all numbers <10000 reachable from 0
        while (unexplored.Count > 0)
        {
            int v = unexplored.First();
            unexplored.Remove(v);
            if (!numbers.Contains(v))
            {
                foreach (var b in buttons)
                {
                    int newNumber = PressButton(v, b);
                    if (newNumber < 10000) unexplored.Add(newNumber);
                }
                numbers.Add(v);
            }
        }
        Console.WriteLine(numbers.Sum());
    }
}