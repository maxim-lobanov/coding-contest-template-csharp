#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    
    var edges = new List<HashSet<int>>();

    foreach (var line in input.Lines)
    {
        var ids = line.Tokens<int>('-', ',');
        foreach(var y in ids[1..])
        {
            while (edges.Count <= Math.Max(ids[0], y))
                edges.Add([]);
            edges[ids[0]].Add(y);
            edges[y].Add(ids[0]);
        }
    }

    var dist = new int[edges.Count + 1];
    var queue = new Queue<int>();

    for (int i = 1; i < edges.Count; i++)
    {
        if (edges[i].Count < 4)
        {
            queue.Enqueue(i);
            dist[i] = 1;
        }
    }

    while (queue.Count > 0)
    {
        int cur = queue.Dequeue();
        foreach (int next in edges[cur])
        {
            if (dist[next] == 0)
            {
                dist[next] = dist[cur] + 1;
                queue.Enqueue(next);
            }
        }
    }

    return dist.IndexOf(dist.Max()).ToString();
}
