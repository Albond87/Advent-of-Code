public class Puzzle09 : Puzzle
{
    readonly int width, height;
    char[][] board;

    // Sets of characters which mean there is a connected trace in a direction
    readonly HashSet<char> upTrace = ['|', 'F', '7'];
    readonly HashSet<char> downTrace = ['|', 'L', 'J'];
    readonly HashSet<char> leftTrace = ['-', 'F', 'L'];
    readonly HashSet<char> rightTrace = ['-', '7', 'J'];

    // Map of consecutive directions to the character representing that move
    readonly Dictionary<string, char> tileChar = new()
    {
        {"UU", '|'},
        {"UL", '7'},
        {"UR", 'F'},
        {"DD", '|'},
        {"DL", 'J'},
        {"DR", 'L'},
        {"LU", 'L'},
        {"LD", 'F'},
        {"LL", '-'},
        {"RU", 'J'},
        {"RD", '7'},
        {"RR", '-'},
    };

    // For printing the board in a more readable way
    readonly Dictionary<char, char> readableTiles = new()
    {
        {'.', '.'},
        {'-', '─'},
        {'|', '|'},
        {'#', '█'},
        {'F', '╭'},
        {'L', '╰'},
        {'7', '╮'},
        {'J', '╯'},
    };
    
    public Puzzle09() : base("09")
    {
        width = inputs[0].Length;
        height = inputs.Length;
        board = new char[height][];
        for (int y=0; y<height; y++)
        {
            board[y] = inputs[y].ToArray();
        }
    }

    long CalculateTime()
    {
        Dictionary<char, int> printTime = new()
        {
            {'|', 2},
            {'-', 3},
            {'F', 5},
            {'7', 7},
            {'L', 11},
            {'J', 13}
        };

        long total = 0;
        for (int y=0; y<height; y++)
        {
            for (int x=0; x<width; x++)
            {
                if (printTime.TryGetValue(board[y][x], out int t))
                {
                    total += t * (1 + y + x*1000);
                }
            }
        }
        return total;
    }

    public override void Part1()
    {
        // Keep looping over the board to fill in tiles until no more can be filled
        bool changed = true;
        while (changed)
        {
            changed = false;

            for (int y=0; y<height; y++)
            {
                for (int x=0; x<width; x++)
                {
                    if (board[y][x] == '.')
                    {
                        // Check if there are traces which must be connected
                        bool up, down, left, right;
                        up = y>0 && upTrace.Contains(board[y-1][x]);
                        down = y<height-1 && downTrace.Contains(board[y+1][x]);
                        left = x>0 && leftTrace.Contains(board[y][x-1]);
                        right = x<width-1 && rightTrace.Contains(board[y][x+1]);

                        if (up && down) board[y][x] = '|';
                        else if (left && right) board[y][x] = '-';
                        else if (down && right) board[y][x] = 'F';
                        else if (down && left) board[y][x] = '7';
                        else if (up && right) board[y][x] = 'L';
                        else if (up && left) board[y][x] = 'J';

                        // Check if the trace is limited to only two directions
                        up = up || (y>0 && board[y-1][x]=='.');
                        down = down || (y<height-1 && board[y+1][x]=='.');
                        left = left || (x>0 && board[y][x-1]=='.');
                        right = right || (x<width-1 && board[y][x+1]=='.');

                        if (up && down && !left && !right) board[y][x] = '|';
                        else if (!up && !down && left && right) board[y][x] = '-';
                        else if (!up && down && !left && right) board[y][x] = 'F';
                        else if (!up && down && left && !right) board[y][x] = '7';
                        else if (up && !down && !left && right) board[y][x] = 'L';
                        else if (up && !down && left && !right) board[y][x] = 'J';

                        if (board[y][x] != '.') changed = true;
                    }
                }
            }
        }
        Console.WriteLine(CalculateTime());
    }

    // Follow along the trace from the given position and direction until an empty tile is reached
    int[] FollowTraceToEmptyTile(int x, int y, int direction)
    {
        while (board[y][x] != '.')
        {
            switch (board[y][x])
            {
                case '|':
                    // Keep moving in the same direction
                    break;

                case '-':
                    // Keep moving in the same direction
                    break;

                case 'F':
                    if (direction == 'U') direction = 'R';
                    else direction = 'D';
                    break;

                case '7':
                    if (direction == 'U') direction = 'L';
                    else direction = 'D';
                    break;
                
                case 'L':
                    if (direction == 'D') direction = 'R';
                    else direction = 'U';
                    break;

                case 'J':
                    if (direction == 'D') direction = 'L';
                    else direction = 'U';
                    break;
                
                default:
                    // Impossible case but return anyway
                    return [x,y];
            }

            if (direction == 'U') y -= 1;
            else if (direction == 'D') y += 1;
            else if (direction == 'L') x -= 1;
            else if (direction == 'R') x += 1;
        }
        return [x,y];
    }

    public override void Part2()
    {
        // Keep looping over the board to fill in tiles until no more can be filled
        // Same as part 1 but with an extra rule to determine tiles by preventing short loops
        bool changed = true;
        while (changed)
        {
            changed = false;

            for (int y=0; y<height; y++)
            {
                for (int x=0; x<width; x++)
                {
                    if (board[y][x] == '.')
                    {
                        // Check if there are traces which must be connected
                        bool up, down, left, right;
                        up = y>0 && upTrace.Contains(board[y-1][x]);
                        down = y<height-1 && downTrace.Contains(board[y+1][x]);
                        left = x>0 && leftTrace.Contains(board[y][x-1]);
                        right = x<width-1 && rightTrace.Contains(board[y][x+1]);

                        if (up && down) board[y][x] = '|';
                        else if (left && right) board[y][x] = '-';
                        else if (down && right) board[y][x] = 'F';
                        else if (down && left) board[y][x] = '7';
                        else if (up && right) board[y][x] = 'L';
                        else if (up && left) board[y][x] = 'J';

                        if (board[y][x] == '.')
                        {
                            // Find if each direction can be connected to
                            up = up || (y>0 && board[y-1][x]=='.');
                            down = down || (y<height-1 && board[y+1][x]=='.');
                            left = left || (x>0 && board[y][x-1]=='.');
                            right = right || (x<width-1 && board[y][x+1]=='.');

                            // For each direction, check if a loop would be created by connecting with a different direction
                            // If so, disallow that other direction
                            if (up)
                            {
                                int[] loopCheck = FollowTraceToEmptyTile(x, y-1, 'U');
                                if (loopCheck[0]==x && loopCheck[1] == y+1) down = false;
                                else if (loopCheck[1]==y && loopCheck[0] == x-1) left = false;
                                else if (loopCheck[1]==y && loopCheck[0] == x+1) right = false;
                            }
                            if (down)
                            {
                                int[] loopCheck = FollowTraceToEmptyTile(x, y+1, 'D');
                                if (loopCheck[0]==x && loopCheck[1] == y-1) up = false;
                                else if (loopCheck[1]==y && loopCheck[0] == x-1) left = false;
                                else if (loopCheck[1]==y && loopCheck[0] == x+1) right = false;
                            }
                            if (left)
                            {
                                int[] loopCheck = FollowTraceToEmptyTile(x-1, y, 'L');
                                if (loopCheck[1]==y && loopCheck[0] == x+1) right = false;
                                else if (loopCheck[0]==x && loopCheck[1] == y-1) up = false;
                                else if (loopCheck[0]==x && loopCheck[1] == y+1) down = false;
                            }
                            if (right)
                            {
                                int[] loopCheck = FollowTraceToEmptyTile(x+1, y, 'R');
                                if (loopCheck[1]==y && loopCheck[0] == x-1) left = false;
                                else if (loopCheck[0]==x && loopCheck[1] == y-1) up = false;
                                else if (loopCheck[0]==x && loopCheck[1] == y+1) down = false;
                            }

                            // Check if the trace is limited to only two directions
                            if (up && down && !left && !right) board[y][x] = '|';
                            else if (!up && !down && left && right) board[y][x] = '-';
                            else if (!up && down && !left && right) board[y][x] = 'F';
                            else if (!up && down && left && !right) board[y][x] = '7';
                            else if (up && !down && !left && right) board[y][x] = 'L';
                            else if (up && !down && left && !right) board[y][x] = 'J';
                        }

                        if (board[y][x] != '.') changed = true;
                    }
                }
            }
        }
        Console.WriteLine(CalculateTime());
    }
}