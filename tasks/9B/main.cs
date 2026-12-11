#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var grid = input.Grid();
    int n = grid.Length;
    int m = grid[0].Length;

    // up, right, down, left
    var directions = new Point[] { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
    var shapes = new Dictionary<char, int[]>
    {
        ['|'] = [0, 2],
        ['-'] = [1, 3],
        ['F'] = [1, 2],
        ['7'] = [2, 3],
        ['L'] = [0, 1],
        ['J'] = [0, 3],
    };

    // links[y][x][d]: 0 = unknown, 1 = connected, -1 = not connected
    var links = grid.Select(row => row.Select(_ => new int[4]).ToArray()).ToArray();
    bool changed = false;

    bool IsInside(Point p) => p.X >= 0 && p.X < m && p.Y >= 0 && p.Y < n;

    Point Move(Point p, int d) => new(p.X + directions[d].X, p.Y + directions[d].Y);

    int CountLinks(Point p, int value) => links[p.Y][p.X].Count(l => l == value);

    void SetLink(Point p, int d, int value)
    {
        if (links[p.Y][p.X][d] != 0)
        {
            return;
        }

        links[p.Y][p.X][d] = value;
        var next = Move(p, d);
        if (IsInside(next))
        {
            links[next.Y][next.X][(d + 2) % 4] = value;
        }
        changed = true;
    }

    (Point, int) FindTraceEnd(Point start)
    {
        var cur = start;
        int from = -1;
        int length = 1;
        while (true)
        {
            int d = Enumerable.Range(0, 4).FirstOrDefault(d => d != from && links[cur.Y][cur.X][d] == 1, -1);
            if (d == -1)
            {
                return (cur, length);
            }

            cur = Move(cur, d);
            from = (d + 2) % 4;
            length++;
        }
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

    int traceCells = 0;
    for (int y = 0; y < n; y++)
    {
        for (int x = 0; x < m; x++)
        {
            var p = new Point(x, y);
            if (grid[y][x] != '#')
            {
                traceCells++;
            }

            for (int d = 0; d < 4; d++)
            {
                var next = Move(p, d);
                if (grid[y][x] == '#' || !IsInside(next) || grid[next.Y][next.X] == '#')
                {
                    SetLink(p, d, -1);
                }
                else if (shapes.TryGetValue(grid[y][x], out var shapeDirections))
                {
                    SetLink(p, d, shapeDirections.Contains(d) ? 1 : -1);
                }
            }
        }
    }

    do
    {
        changed = false;

        // Rule 1: every trace connects in exactly two directions
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < m; x++)
            {
                var p = new Point(x, y);
                if (grid[y][x] == '#')
                {
                    continue;
                }

                int connected = CountLinks(p, 1);
                int unknown = CountLinks(p, 0);
                int value = connected == 2 ? -1 : connected + unknown == 2 ? 1 : 0;
                if (value == 0)
                {
                    continue;
                }

                for (int d = 0; d < 4; d++)
                {
                    SetLink(p, d, value);
                }
            }
        }

        // Rule 2: never close a loop that doesn't cover the whole board
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < m; x++)
            {
                var start = new Point(x, y);
                if (grid[y][x] == '#' || CountLinks(start, 1) != 1)
                {
                    continue;
                }

                var (end, length) = FindTraceEnd(start);
                if (length == traceCells)
                {
                    continue;
                }

                for (int d = 0; d < 4; d++)
                {
                    if (Move(start, d) == end)
                    {
                        SetLink(start, d, -1);
                    }
                }
            }
        }
    } while (changed);

    long result = 0;
    for (int y = 0; y < n; y++)
    {
        for (int x = 0; x < m; x++)
        {
            var connectedDirections = Enumerable.Range(0, 4).Where(d => links[y][x][d] == 1).ToArray();
            if (connectedDirections.Length == 2)
            {
                grid[y][x] = shapes.First(s => s.Value.SequenceEqual(connectedDirections)).Key;
            }
            result += GetScore(new Point(x, y));
        }
    }

    return result.ToString();
}

record Point(int X, int Y);
