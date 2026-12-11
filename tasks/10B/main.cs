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
    var queue = new PriorityQueue<AllRobotsPositions, int>();
    var visited = new Dictionary<AllRobotsPositions, int>();
    var goalDistances = GetGoalDistances(grid);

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
    queue.Enqueue(startPosition, GetScore(startPosition, goalDistances));
    visited[startPosition] = 0;

    while (queue.Count > 0)
    {
        var currentPos = queue.Dequeue();
        int distance = visited[currentPos];

        if (IsEndPosition(grid, currentPos))
        {
            return distance;
        }

        foreach (var nextPos in GetNextPositions(grid, currentPos))
        {
            int nextDistance = distance + 1;
            if (visited.TryGetValue(nextPos, out int previousDistance) && previousDistance <= nextDistance)
            {
                continue;
            }

            visited[nextPos] = nextDistance;
            queue.Enqueue(nextPos, nextDistance + GetScore(nextPos, goalDistances));
        }
    }

    return 0;
}

static int[][] GetGoalDistances(char[][] grid)
{
    var distances = grid.Select(row => Enumerable.Repeat(-1, row.Length).ToArray()).ToArray();
    var queue = new Queue<Point>();
    for (int y = 0; y < grid.Length; y++)
    {
        for (int x = 0; x < grid[y].Length; x++)
        {
            if (grid[y][x] == 'S')
            {
                distances[y][x] = 0;
                queue.Enqueue(new Point(x, y));
            }
        }
    }

    var shifts = new Point[] { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };
    while (queue.Count > 0)
    {
        var point = queue.Dequeue();
        foreach (var shift in shifts)
        {
            int x = point.X + shift.X;
            int y = point.Y + shift.Y;
            if (y < 0 || y >= grid.Length || x < 0 || x >= grid[y].Length)
            {
                continue;
            }

            if (grid[y][x] == '#')
            {
                continue;
            }

            if (distances[y][x] > -1)
            {
                continue;
            }

            distances[y][x] = distances[point.Y][point.X] + 1;
            queue.Enqueue(new Point(x, y));
        }
    }

    return distances;
}

static int GetScore(AllRobotsPositions position, int[][] goalDistances)
{
    int result = 0;
    foreach (var point in position.Points)
    {
        result = Math.Max(result, goalDistances[point.Y][point.X]);
    }
    return result;
}

static IEnumerable<AllRobotsPositions> GetNextPositions(char[][] grid, AllRobotsPositions current)
{
    int robotsCount = current.Points.Length;
    var shifts = new Point[] { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };

    foreach (var shift in shifts)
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