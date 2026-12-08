public class Puzzle07 : Puzzle
{
    public Puzzle07() : base("07") { }

    int[] GetLocation(string name)
    {
        string line = inputs.FirstOrDefault(i => i.StartsWith(name+" "), "");

        if (line == "") 
        {
            Console.WriteLine(name);
            return [0, 0];
        }

        string[] words = line.Split(' ');
        
        // A is at x,y
        if (words[2] == "at")
        {
            return words[3].Split(',').Select(int.Parse).ToArray();
        }

        // A is at dx,dy from B
        if (words[3] == "from")
        {
            int[] origin = GetLocation(words[4]);
            // if (origin.Length == 0)
            // {
            //     // B didn't have an entry so 
            // }
            int dx = int.Parse(words[2].Split(',')[0]);
            int dy = int.Parse(words[2].Split(',')[1]);
            return [origin[0]+dx, origin[1]+dy];
        }

        // A is between B and C
        if (words[2] == "between")
        {
            int[] point1 = GetLocation(words[3]);
            int[] point2 = GetLocation(words[5]);
            return [(point1[0]+point2[0])/2, (point1[1]+point2[1])/2];
        }

        return [];
    }

    public override void Part1()
    {
        PrintList(GetLocation("SHOVEL"));
    }

    public override void Part2()
    {
        // Part 1 method doesn't work for part 2 as there is no input line beginning with X
        // PrintList(GetLocation("X"));

        // Below is an attempt at calculating locations - can only calculate a fraction
        // of locations, others require solving linear equations

        // Dictionary<string, int[]> locations = [];
        // List<string> remainingInputs = [];

        // foreach (var line in inputs)
        // {
        //     string[] words = line.Split(' ');
        //     if (words[2] == "at")
        //     {
        //         locations[words[0]] = words[3].Split(',').Select(int.Parse).ToArray();
        //     }
        //     else
        //     {
        //         remainingInputs.Add(line);
        //     }
        // }
        // Console.WriteLine(locations.Count);

        // bool changed = true;
        
        // while (changed)
        // {
        //     List<string> nextRemainingInputs = [];
        //     changed = false;
        //     foreach (var line in remainingInputs)
        //     {
        //         string[] words = line.Split(' ');
        //         int[]? origin, point1, point2;
        //         if (words[3] == "from" && locations.TryGetValue(words[4], out origin))
        //         {
        //             int dx = int.Parse(words[2].Split(',')[0]);
        //             int dy = int.Parse(words[2].Split(',')[1]);
        //             locations[words[0]] = [origin[0] + dx, origin[1] + dy];
        //             changed = true;
        //         }
        //         else if (words[3] == "from" && locations.TryGetValue(words[0], out origin))
        //         {
        //             int dx = int.Parse(words[2].Split(',')[0]);
        //             int dy = int.Parse(words[2].Split(',')[1]);
        //             locations[words[4]] = [origin[0] - dx, origin[1] - dy];
        //             changed = true;
        //         }
        //         else if (words[2] == "between" && locations.TryGetValue(words[3], out point1) && locations.TryGetValue(words[5], out point2))
        //         {
        //             locations[words[0]] = [(point1[0]+point2[0])/2, (point1[1]+point2[1])/2];
        //             changed = true;
        //         }
        //         else if (words[2] == "between" && locations.TryGetValue(words[3], out point1) && locations.TryGetValue(words[0], out point2))
        //         {
        //             int dx = point2[0] - point1[0];
        //             int dy = point2[1] - point1[1]; 
        //             locations[words[5]] = [point2[0] + dx, point2[1] + dy];
        //             changed = true;
        //         }
        //         else if (words[2] == "between" && locations.TryGetValue(words[5], out point1) && locations.TryGetValue(words[0], out point2))
        //         {
        //             int dx = point2[0] - point1[0];
        //             int dy = point2[1] - point1[1]; 
        //             locations[words[3]] = [point2[0] + dx, point2[1] + dy];
        //             changed = true;
        //         }
        //         else
        //         {
        //             string lineMatch = inputs.FirstOrDefault(i => !i.StartsWith(words[0]+" ") && i.EndsWith(line[words[0].Length..]), "");
        //             if (lineMatch != "" && locations.TryGetValue(lineMatch.Split(' ')[0], out int[]? matchingWord))
        //             {
        //                 locations[words[0]] = matchingWord;
        //             }
        //             nextRemainingInputs.Add(line);
        //         }
        //     }
        //     remainingInputs = nextRemainingInputs;
        // }

        Console.WriteLine("Part 2 solved in python (Puzzle07.py)");
    }
}