#:sdk Microsoft.NET.Sdk

using System.Runtime.CompilerServices;

Solver.Run(Solve);

static string Solve(Input input)
{
    var grid = input.Grid();
    int n = grid.Length;
    int m = grid[0].Length;
    
    List<Point> GetFreeCellsAround(Point p)
    {
        var potentialCells = new List<Point>()
        {
            new(p.X - 1, p.Y),
            new(p.X + 1, p.Y),
            new(p.X, p.Y - 1),
            new(p.X, p.Y + 1)
        };
        return potentialCells.Where(p => p.X >= 0 && p.X < m && p.Y >= 0 && p.Y < n).Where(p => grid[p.Y][p.X] == '.').ToList();
    }

    char? GetCandidate(Point p)
    {
        char GetCell(int x, int y) => (y < 0 || y >= grid.Length || x < 0 || x >= grid[0].Length) ? '#' : grid[y][x];

        if (grid[p.Y][p.X] != '.')
        {
            return null;
        }

        // possible symbols: '#', '.', '|', '-', 'F', '7', 'L', 'J'

        char left = GetCell(p.X - 1, p.Y);
        char right = GetCell(p.X + 1, p.Y);
        char top = GetCell(p.X, p.Y - 1);
        char bottom = GetCell(p.X, p.Y + 1);

        bool canGoLeft = left == '.' || left == '-' || left == 'F' || left == 'L';
        bool shouldGoLeft = left == '-' || left == 'F' || left == 'L';
        bool canGoRight = right == '.' || right == '-' || right == '7' || right == 'J';
        bool shouldGoRight = right == '-' || right == '7' || right == 'J';
        bool canGoTop = top == '.' || top == '|' || top == 'F' || top == '7';
        bool shouldGoTop = top == '|' || top == 'F' || top == '7';
        bool canGoBottom = bottom == '.' || bottom == '|' || bottom == 'L' || bottom == 'J';
        bool shouldGoBottom = bottom == '|' || bottom == 'L' || bottom == 'J';


        if (!canGoTop && !canGoBottom)
        {
            return '-';
        }
        if (!canGoLeft && !canGoRight)
        {
            return '|';
        }
        if (!canGoLeft && !canGoTop)
        {
            return 'F';
        }
        if (!canGoRight && !canGoTop)
        {
            return '7';
        }
        if (!canGoLeft && !canGoBottom)
        {
            return 'L';
        }
        if (!canGoRight && !canGoBottom)
        {
            return 'J';
        }
        
        if (shouldGoLeft && shouldGoRight)
        {
            return '-';
        }
        if (shouldGoTop && shouldGoBottom)
        {
            return '|';
        }
        if (shouldGoBottom && shouldGoRight)
        {
            return 'F';
        }
        if (shouldGoBottom && shouldGoLeft)
        {
            return '7';
        }
        if (shouldGoTop && shouldGoRight)
        {
            return 'L';
        }
        if (shouldGoTop && shouldGoLeft)
        {
            return 'J';
        }

        return null;
    }

    int GetScore(Point p)
    {
        int baseScore = grid[p.Y][p.X] switch
        {
            '|' => 2,
            '-' => 3,
            'F' => 5,
            '7' => 7,
            'L' => 11,
            'J' => 13,
            _ => 0
        };

        return baseScore * (1 + p.Y + p.X * 1000);
    }

    var queue = new Queue<Point>();
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[0].Length; x++)
        {
            if (grid[y][x] != '.')
            {
                foreach (var next in GetFreeCellsAround(new Point(x, y)))
                {
                    queue.Enqueue(next);
                }
            }
        }
    }
    queue.Enqueue(new(0, 0));
    queue.Enqueue(new(0, n - 1));
    queue.Enqueue(new(m - 1, 0));
    queue.Enqueue(new(m - 1, n - 1));

    while (queue.Count > 0)
    {
        var cur = queue.Dequeue();
        if (grid[cur.Y][cur.X] == '.')
        {
            if (GetCandidate(cur) is char candidate)
            {
                grid[cur.Y][cur.X] = candidate;
                foreach (var next in GetFreeCellsAround(cur))
                {
                    queue.Enqueue(next);
                }
            }
        }
    }

    long result = 0;
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[0].Length; x++)
        {
            result += GetScore(new Point(x, y));
        }
    }

    if (true)
    {
        DebugOutput.PrintGrid(grid);
    }

    return result.ToString();
}

record Point(int X, int Y);