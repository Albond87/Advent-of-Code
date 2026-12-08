public class Puzzle08 : Puzzle
{
    readonly string seed;
    readonly int start, length, seedLen;
    
    public Puzzle08() : base("08")
    {
        seed = inputs[0][6..];
        start = int.Parse(inputs[1][16..]);
        length = int.Parse(inputs[2][17..]);
        seedLen = seed.Length;
    }

    char GetLetter(double position)
    {
        if (position <= seedLen) return seed[(int)position-1];

        // Which step number the letter will be determined at, using quadratic formula
        double stepNumber = (double)Math.Ceiling(-0.5 + Math.Sqrt(0.25 - (2*(seedLen - position))));
        // The total number of letters after that step (using triangular number formula)
        double lengthAfterStep = (double)((0.5 * Math.Pow(stepNumber, 2)) + (0.5 * stepNumber) + seedLen);
        // How far into the letters copied at that step the desired letter is
        double positionWithinStep = lengthAfterStep-position;

        // Get the letter at the position it will be copied from
        return GetLetter(stepNumber + positionWithinStep);
    }

    public override void Part1()
    {
        string extended = seed;
        int step = 1;
        while (extended.Length < start + length)
        {
            extended += string.Concat(extended.Substring(step-1, step).Reverse());;
            step++;
        }
        Console.WriteLine(extended.Substring(start-1, length));
    }

    public override void Part2()
    {
        double start2 = start + 100000000000000;
        string password = "";
        for (double letter = start2; letter < start2 + length; letter++)
        {
            password += GetLetter(letter);
        }
        Console.WriteLine(password);
    }
}