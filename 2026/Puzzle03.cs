public class Puzzle03 : Puzzle
{
    readonly List<int>[] trees;
    readonly int width, height;

    public Puzzle03() : base("03")
    {
        width = inputs[0].Length;
        height = inputs.Length;
        trees = new List<int>[height];
        for (int y=0; y<height; y++)
        {
            List<int> rowTrees = [];
            for (int x=0; x<width; x++)
            {
                if (inputs[y][x] == '#') rowTrees.Add(x);
            }
            trees[y] = rowTrees;
        }
    }

    public override void Part1()
    {
        int count = 0;

        for (int y=0; y<height-1; y++)
        {
            for (int i=0; i<trees[y].Count; i++)
            {
                int x1 = trees[y][i];

                // Check every tree to the right to find matching corners below
                foreach (int x2 in trees[y].Skip(i + 1))
                {
                    int length = x2-x1;
                    if (y + length < height)
                    {
                        if (trees[y+length].Contains(x1) && trees[y+length].Contains(x2)) count++;
                    }
                }
            }
        }
        Console.WriteLine(count);
    }

    public override void Part2()
    {
        int count = 0;

        for (int y1=0; y1<height-1; y1++)
        {
            foreach (int x1 in trees[y1])
            {
                // The second y position is limited by the height and also by x1
                int y2Limit = y1+x1 >= height ? height-1 : y1+x1;
                for (int y2=y1; y2<=y2Limit; y2++)
                {
                    int dy = y2-y1;

                    // Find every other tree which is below and/or to the right of the current tree
                    foreach (int x2 in trees[y2].SkipWhile(x => x<=x1))
                    {
                        int dx = x2-x1;
                        int y3 = y1+dx;
                        int y4 = y1+dx+dy;
                        
                        if (y4 < height)
                        {
                            int x3 = x1-dy;
                            int x4 = x1+dx-dy;
                            if (trees[y3].Contains(x3) && trees[y4].Contains(x4)) count++;
                        }
                    }
                }
            }
        }
        Console.WriteLine(count);
    }
}