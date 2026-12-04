public class Puzzle04 : Puzzle
{
    public Puzzle04() : base("04") { }

    static int FindMinInstructions(string barcode, int min)
    {
        int max = barcode.Length;

        // Check candidate repeating sequences of increasing length up to the max length minus 1
        for (int l=min; l<max; l++)
        {
            string sequence = barcode[.. l];
            bool success = true;
            
            // Check if each subsection of the barcode matches the repeating sequence
            for (int i=l; i<max; i+=l)
            {
                string subcode = (i+l > max) ? barcode[i..] : barcode[i..(i+l)];
                for (int c=0; c<subcode.Length; c++)
                {
                    // ? can match with anything
                    if (subcode[c] == '?') continue;
                    
                    // Replace ? in the repeating sequence if a certain colour is observed
                    if (sequence[c] == '?')
                    {
                        sequence = sequence[..c] + subcode[c] + sequence[(c+1)..];
                    }
                    // If there's a clash the sequence doesn't work, move onto the next candidate
                    else if (sequence[c] != subcode[c])
                    {
                        success = false;
                        break;
                    }
                }
                if (!success) break;
            }
            if (success) return l;
        }

        return barcode.Length;
    }

    public override void Part1()
    {
        int total = 0;
        foreach (var barcode in inputs)
        {
            // Get set of unique characters in the barcode
            HashSet<char> unique = [.. barcode];

            bool qMarks = unique.Contains('?');

            // Easy case - only one unique colour (or one colour plus question marks)
            if (unique.Count == 1 || (unique.Count == 2 && qMarks)) total += 1;
            // Second easy case - every character is unique with no question marks
            else if (!qMarks && unique.Count == barcode.Length) total += barcode.Length;
            else if (qMarks) total += FindMinInstructions(barcode, unique.Count-1);
            else total += FindMinInstructions(barcode, unique.Count);
        }
        Console.WriteLine(total);
    }

    public override void Part2()
    {
        string barcode = string.Concat(inputs);
        Console.WriteLine(FindMinInstructions(barcode, 6));
    }
}