#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var t = input.Lines[..3].Select(l => l.Tokens<long>(',')).ToArray();
    int query = int.Parse(input.Lines[3]);

    var edges = new Dictionary<int, List<int>>();
    foreach (var line in input.Lines[4..])
    {
        var ids = line.Tokens<int>('-', ',');
        foreach (var y in ids[1..])
        {
            edges.TryAdd(ids[0], []);
            edges.TryAdd(y, []);
            edges[ids[0]].Add(y);
            edges[y].Add(ids[0]);
        }
    }

    Dictionary<int, long> Bfs(int from)
    {
        var dist = new Dictionary<int, long>();
        var queue = new Queue<int>();

        dist.Add(from, 0);
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            int cur = queue.Dequeue();

            foreach(var next in edges[cur])
            {
                if (!dist.ContainsKey(next))
                {
                    dist.Add(next, dist[cur] + 1);
                    queue.Enqueue(next);
                }
            }
        }

        return dist;
    }

    var corners = edges.Keys.Where(k => edges[k].Count == 2).ToList();
    int cornerA = corners[0];
    var dA = Bfs(cornerA);
    int cornerB = corners.Skip(1).MinBy(c => dA[c]);
    var dB = Bfs(cornerB);
    long side = dA[cornerB]; // n - 1

    // Row and column of light
    (long R, long C) Cell(int id) => ((dA[id] + dB[id] - side) / 2, (dA[id] - dB[id] + side) / 2);

    // All 8 ways to lay the grid on the plane (X = right, Y = down)
    Func<(long R, long C), (long X, long Y)>[] layouts =
    [
        p => (p.C, p.R), p => (-p.R, p.C), p => (-p.C, -p.R), p => (p.R, -p.C),  // rotations
        p => (-p.C, p.R), p => (p.R, p.C), p => (p.C, -p.R), p => (-p.R, -p.C),  // mirrored
    ];

    foreach (var layout in layouts)
    {
        // Shift the layout so that light 1 lands exactly on its target
        var p1 = layout(Cell(1));
        (long, long) Place(int id)
        {
            var p = layout(Cell(id));
            return (p.X - p1.X + t[0][0], p.Y - p1.Y + t[0][1]);
        }

        if (Place(2) == (t[1][0], t[1][1]) && Place(3) == (t[2][0], t[2][1]))
        {
            var (x, y) = Place(query);
            return $"{x},{y}";
        }
    }

    throw new InvalidOperationException("No solution found");
}
