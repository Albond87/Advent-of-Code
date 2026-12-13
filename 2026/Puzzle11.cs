public class Puzzle11 : Puzzle
{
    public Puzzle11() : base("11") { }

    public override void Part1()
    {
        long acc = 2026;
        foreach (var line in inputs)
        {
            var instruction = line.Split(' ').ToArray();
            bool execute = true;
            if (instruction.Length == 9)
            {
                if (instruction[7] == "<") execute = acc < long.Parse(instruction[8]);
                else execute = acc > long.Parse(instruction[8]);
            }
            if (execute)
            {
                if (instruction[3] == "+") acc += long.Parse(instruction[4]);
                else acc = long.Parse(instruction[2]) - acc;
            }
        }
        Console.WriteLine(acc);
    }

    public override void Part2()
    {
        // Work backwards from the final acc value to every possible input value
        // Store possible values as ranges as there are too many individual values
        List<long[]> accRanges = [[2026, 2026]];
        foreach (var line in inputs.Reverse())
        {
            var instruction = line.Split(' ').ToArray();
            List<long[]> prevAccRanges = [];

            char operation = instruction[3][0];
            long operand = long.Parse(operation=='+' ? instruction[4] : instruction[2]);

            // Calculate the input values which would result in the current values
            if (operation == '+')
            {
                foreach (long[] acc in accRanges) prevAccRanges.Add([acc[0]-operand, acc[1]-operand]);
            }
            else
            {
                foreach (long[] acc in accRanges) prevAccRanges.Add([operand-acc[1], operand-acc[0]]);
            }

            // Conditional lines
            if (instruction.Length == 9)
            {
                long limit = long.Parse(instruction[8]);
                if (instruction[7] == "<")
                {
                    // Only keep calculated inputs if they meet the condition
                    prevAccRanges.RemoveAll(a=> !(a[0] < limit));
                    foreach (long[] acc in prevAccRanges)
                    {
                        if (!(acc[1] < limit)) acc[1] = limit-1;
                    }
                    // Any current values which do not meet the condition are also possible inputs
                    foreach (long[] acc in accRanges)
                    {
                        if (!(acc[0] < limit)) prevAccRanges.Add(acc);
                        else if (!(acc[1] < limit)) prevAccRanges.Add([limit, acc[1]]);
                    }
                }
                else
                {
                    // Only keep calculated inputs if they meet the condition
                    prevAccRanges.RemoveAll(a=> !(a[1] > limit));
                    foreach (long[] acc in prevAccRanges)
                    {
                        if (!(acc[0] > limit)) acc[0] = limit+1;
                    }
                    // Any current values which do not meet the condition are also possible inputs
                    foreach (long[] acc in accRanges)
                    {
                        if (!(acc[1] > limit)) prevAccRanges.Add(acc);
                        else if (!(acc[0] > limit)) prevAccRanges.Add([acc[0], limit]);
                    }
                }
            }
            accRanges = prevAccRanges;

            // Merge consecutive ranges
            int i=0;
            while (i < accRanges.Count)
            {
                var lowerRangeIndex = accRanges.FindIndex(i+1, r => r[1]==accRanges[i][0] || r[1]==accRanges[i][0]-1);
                if (lowerRangeIndex != -1)
                {
                    accRanges[i][0] = accRanges[lowerRangeIndex][0];
                    accRanges.RemoveAt(lowerRangeIndex);
                }
                var upperRangeIndex = accRanges.FindIndex(i+1, r => r[0]==accRanges[i][1] || r[0]==accRanges[i][1]+1);
                if (upperRangeIndex != -1)
                {
                    accRanges[i][1] = accRanges[upperRangeIndex][1];
                    accRanges.RemoveAt(upperRangeIndex);
                }
                i++;
            }
        }
        Console.WriteLine(accRanges.Sum(r=>r[1]-r[0]+1));
    }
}