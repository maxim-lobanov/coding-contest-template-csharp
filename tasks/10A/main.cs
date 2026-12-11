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
    var queue = new Queue<Point>();
    var visited = grid.Select(a => a.Select(b => -1).ToArray()).ToArray();
    var finishPoints = new List<Point>();

    int n = grid.Length;
    int m = grid[0].Length;
    
    for (int y = 0; y < n; y++)
    {
        for (int x = 0; x < m; x++)
        {
            if (grid[y][x] == '@')
            {
                visited[y][x] = 0;
                queue.Enqueue(new Point(x, y));
            }
            else if (grid[y][x] == 'S')
            {
                finishPoints.Add(new Point(x, y));   
            }
        }
    }

    while (queue.Count > 0)
    {
        var cur = queue.Dequeue();

        var nextPoints = new Point[]
        {
            new (cur.X - 1, cur.Y),
            new (cur.X + 1, cur.Y),
            new (cur.X, cur.Y - 1),
            new (cur.X, cur.Y + 1)
        };
        foreach (var nextPoint in nextPoints)
        {
            if (nextPoint.X < 0 || nextPoint.X >= m || nextPoint.Y < 0 || nextPoint.Y >= n)
            {
                continue;
            }

            if (grid[nextPoint.Y][nextPoint.X] == '#')
            {
                continue;
            }

            if (visited[nextPoint.Y][nextPoint.X] == -1)
            {
                visited[nextPoint.Y][nextPoint.X] = visited[cur.Y][cur.X] + 1;
                queue.Enqueue(nextPoint);
            }
        }
    }

    int result = 0;
    foreach (var finishPoint in finishPoints)
    {
        if (visited[finishPoint.Y][finishPoint.X] == -1)
        {
            throw new Exception("S is not visited");
        }
        result += visited[finishPoint.Y][finishPoint.X];
    }

    return result;
}

record Point(int X, int Y);