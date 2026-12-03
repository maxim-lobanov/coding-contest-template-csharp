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

            for (int y = i; y < n; y++)
            {
                for (int x = j + 1; x < m; x++)
                {
                    if (grid[y][x] != '#')
                    {
                        continue;
                    }

                    int shiftY = y - i;
                    int shiftX = x - j;

                    if (!(y + shiftX < n && x - shiftY >= 0 && grid[y + shiftX][x - shiftY] == '#'))
                    {
                        continue;
                    }

                    if (!(i + shiftX < n && j - shiftY >= 0 && grid[i + shiftX][j - shiftY] == '#'))
                    {
                        continue;
                    }
                    
                    result++;
                }
            }
        }
    }
    
    return result.ToString();
}
