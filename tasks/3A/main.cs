#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    int result = 0;

    var grid = input.Grid();
    int n = grid.Length;
    int m = grid[0].Length;

    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < m; j++)
        {
            if (grid[i][j] != '#')
            {
                continue;
            }

            for (int size = 1; i + size < n && j + size < m; size++)
            {
                if (grid[i + size][j] == '#' && grid[i][j + size] == '#' && grid[i + size][j + size] == '#')
                {
                    result++;
                }
            }
        }
    }
    
    return result.ToString();
}
