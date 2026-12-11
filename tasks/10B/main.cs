#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    long result = 1;
    foreach (var block in input.Blocks())
    {
        int areaResult = SolveArea(block.Grid());
        result *= areaResult;
    }

    return result.ToString();
}

static int SolveArea(char[][] grid)
{
    var queue = new Queue<AllRobotsPositions>();
    var visited = new Dictionary<AllRobotsPositions, int>();

    int n = grid.Length;
    int m = grid[0].Length;
    
    var startPoints = new List<Point>();
    for (int y = 0; y < n; y++)
    {
        for (int x = 0; x < m; x++)
        {
            if (grid[y][x] == '@')
            {
                startPoints.Add(new Point(x, y));
            }
        }
    }
    var startPosition = new AllRobotsPositions(startPoints.ToArray());
    queue.Enqueue(startPosition);
    visited[startPosition] = 0;

    while (queue.Count > 0)
    {
        var currentPos = queue.Dequeue();

        if (IsEndPosition(grid, currentPos))
        {
            return visited[currentPos];
        }

        foreach (var nextPos in GetNextPositions(grid, currentPos))
        {
            if (visited.ContainsKey(nextPos))
            {
                continue;
            }

            visited.Add(nextPos, visited[currentPos] + 1);
            queue.Enqueue(nextPos);
        }
    }

    return 0;
}

static IEnumerable<AllRobotsPositions> GetNextPositions(char[][] grid, AllRobotsPositions current)
{
    int robotsCount = current.Points.Length;
    var potentialShifts = new Point[]
    {
        new (-1, 0),
        new (1, 0),
        new (0, -1),
        new (0, 1)
    };

    foreach (var shift in potentialShifts)
    {
        var newPosition = new Point[robotsCount];
        for (int i = 0; i < robotsCount; i++)
        {
            if (grid[current.Points[i].Y + shift.Y][current.Points[i].X + shift.X] != '#')
            {
                newPosition[i] = new Point(current.Points[i].X + shift.X, current.Points[i].Y + shift.Y);
            }
            else
            {
                newPosition[i] = new Point(current.Points[i].X, current.Points[i].Y);
            }
        }
        yield return new AllRobotsPositions(newPosition);
    }
}

static bool IsEndPosition(char[][] grid, AllRobotsPositions current)
{
    foreach (var point in current.Points)
    {
        if (grid[point.Y][point.X] != 'S')
        {
            return false;
        }
    }

    return true;
}

record Point(int X, int Y);

sealed record AllRobotsPositions(Point[] Points)
{
    private readonly int hash =
        Points.Aggregate(17, (h, p) => unchecked(h * 31 + p.GetHashCode()));

    public bool Equals(AllRobotsPositions? other) =>
        other is not null && Points.SequenceEqual(other.Points);

    public override int GetHashCode() => hash;
}