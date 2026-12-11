#:sdk Microsoft.NET.Sdk

using System.Runtime.CompilerServices;

Solver.Run(Solve);

static string Solve(Input input)
{
    var initialGrid = input.Grid();

    FillConfirmedPoints(initialGrid);

    var foundGrids = new List<char[][]>();
    
    void TryFillFullGrid(char[][] grid)
    {
        var (allVisited, firstUnknownCell) = FindFirstUnknownCell(grid);
        if (allVisited)
        {
            foundGrids.Add(grid);
            return;
        }
        if (firstUnknownCell == null)
        {
            return;
        }

        foreach (var candidateSym in GetPotentialCandidates(grid, firstUnknownCell))
        {
            var candidateGrid = CloneGrid(grid);
            candidateGrid[firstUnknownCell.Y][firstUnknownCell.X] = candidateSym;
            FillConfirmedPoints(candidateGrid);
            TryFillFullGrid(candidateGrid);
        }
    }

    TryFillFullGrid(initialGrid);

    Console.WriteLine($"Found grids: {foundGrids.Count}");
    if (true)
    {
        for (int i = 0; i < foundGrids.Count; i++)
        {
            DebugOutput.PrintGrid(foundGrids[i], label: $"Grid {i}");
        }
    }

    return CalculateGridScore(foundGrids[0]).ToString();
}

static void FillConfirmedPoints(char[][] grid)
{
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

    var potentialStartPoints = new List<Point>()
    {
        new(0, 0),
        new(0, n - 1),
        new(m - 1, 0),
        new(m - 1, n - 1)
    };
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[0].Length; x++)
        {
            if (grid[y][x] != '.')
            {
                foreach (var next in GetFreeCellsAround(new Point(x, y)))
                {
                    potentialStartPoints.Add(next);
                }
            }
        }
    }

    var queue = new Queue<Point>(potentialStartPoints.Distinct());
    while (queue.Count > 0)
    {
        var cur = queue.Dequeue();
        if (grid[cur.Y][cur.X] == '.')
        {
            if (GetCandidate(grid, cur) is char candidate)
            {
                grid[cur.Y][cur.X] = candidate;
                foreach (var next in GetFreeCellsAround(cur))
                {
                    queue.Enqueue(next);
                }
            }
        }
    }
}

static (bool, Point?) FindFirstUnknownCell(char[][] grid)
{
    if (grid[0][0] != 'F')
    {
        throw new Exception("No start point");
    }

    var visited = new HashSet<Point>();
    visited.Add(new Point(0, 0));
    visited.Add(new Point(1, 0));

    var prev = new Point(0, 0);
    var cur = new Point(1, 0);
    Point? firstEmptyCellOnPath = null;

    while (true)
    {
        var next = GetNextPoint(grid, cur, prev);
        if (next == null)
        {
            return (false, null);
        }

        if (grid[next.Y][next.X] == '.')
        {
            firstEmptyCellOnPath = next;
            break;
        }
        if (next.X == 0 && next.Y == 0)
        {
            break;
        }

        visited.Add(next);
        prev = cur;
        cur = next;
    }

    bool allVisited = true;
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[0].Length; x++)
        {
            if (grid[y][x] != '#')
            {
                if (!visited.Contains(new Point(x, y)))
                {
                    allVisited = false;
                }
            }
        }
    }


    return (allVisited, firstEmptyCellOnPath);
}

static Point? GetNextPoint(char[][] grid, Point cur, Point prev)
{
    char pipe = grid[cur.Y][cur.X];
    int dx = prev.X - cur.X;
    int dy = prev.Y - cur.Y;

    return (pipe, dx, dy) switch
    {
        ('-', -1,  0) => new(cur.X + 1, cur.Y),
        ('-',  1,  0) => new(cur.X - 1, cur.Y),
        ('|',  0, -1) => new(cur.X, cur.Y + 1),
        ('|',  0,  1) => new(cur.X, cur.Y - 1),

        ('F',  1,  0) => new(cur.X, cur.Y + 1), // right -> down
        ('F',  0,  1) => new(cur.X + 1, cur.Y), // down -> right
        ('7', -1,  0) => new(cur.X, cur.Y + 1), // left -> down
        ('7',  0,  1) => new(cur.X - 1, cur.Y), // down -> left
        ('L',  0, -1) => new(cur.X + 1, cur.Y), // up -> right
        ('L',  1,  0) => new(cur.X, cur.Y - 1), // right -> up
        ('J',  0, -1) => new(cur.X - 1, cur.Y), // up -> left
        ('J', -1,  0) => new(cur.X, cur.Y - 1), // left -> up

        _ => null
    };
}

static char? GetCandidate(char[][] grid, Point p)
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

static IEnumerable<char> GetPotentialCandidates(char[][] grid, Point p)
{
    char GetCell(int x, int y) => (y < 0 || y >= grid.Length || x < 0 || x >= grid[0].Length) ? '#' : grid[y][x];

    if (grid[p.Y][p.X] != '.')
    {
        yield break;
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

    if (canGoTop && canGoBottom)
    {
        yield return '|';
    }
    if (canGoLeft && canGoRight)
    {
        yield return '-';
    }
    if (canGoRight && canGoTop)
    {
        yield return 'L';
    }
    if (canGoRight && canGoBottom)
    {
        yield return 'F';
    }
    if (canGoLeft && canGoTop)
    {
        yield return 'J';
    }
    if (canGoLeft && canGoBottom)
    {
        yield return '7';
    }
}

static char[][] CloneGrid(char[][] grid)
{
    return grid.Select(row => row.ToArray()).ToArray();
}

static long CalculateGridScore(char[][] grid)
{
    long totalScore = 0;
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[0].Length; x++)
        {
            int baseScore = grid[y][x] switch
            {
                '|' => 2,
                '-' => 3,
                'F' => 5,
                '7' => 7,
                'L' => 11,
                'J' => 13,
                _ => 0
            };

            long localScore = baseScore * (1 + y + x * 1000);
            totalScore += localScore;
        }
    }

    return totalScore;
}

record Point(int X, int Y);