#:sdk Microsoft.NET.Sdk
#:package MathNet.Numerics@5.0.0

using MathNet.Numerics.LinearAlgebra;

Solver.Run(Solve);

static string Solve(Input input)
{
    var pointIndexes = new Dictionary<string, int>();
    int GetPointIndex(string name)
    {
        if (!pointIndexes.TryGetValue(name, out int index))
        {
            index = pointIndexes.Count;
            pointIndexes[name] = index;
        }
        return index;
    }

    // X and Y share the same coefficients, only the right-hand side differs.
    // The number of points is unknown yet: allocate the max (3 per line) and trim after the loop
    var A = Matrix<double>.Build.Dense(input.LineCount, 3 * input.LineCount);
    var bx = Vector<double>.Build.Dense(input.LineCount);
    var by = Vector<double>.Build.Dense(input.LineCount);

    for (int i = 0; i < input.LineCount; i++)
    {
        switch (input[i].Tokens(' ', ','))
        {
            // A = value
            case [string a, "is", "at", string x, string y]:
                A[i, GetPointIndex(a)] = 1;
                bx[i] = x.As<int>();
                by[i] = y.As<int>();
                break;
            // A - B = delta
            case [string a, "is", string dx, string dy, "from", string b]:
                A[i, GetPointIndex(a)] = 1;
                A[i, GetPointIndex(b)] = -1;
                bx[i] = dx.As<int>();
                by[i] = dy.As<int>();
                break;
            // 2C - A - B = 0
            case [string c, "is", "between", string a, "and", string b]:
                A[i, GetPointIndex(c)] = 2;
                A[i, GetPointIndex(a)] = -1;
                A[i, GetPointIndex(b)] = -1;
                break;
            default:
                throw new FormatException($"Unknown formula: {input[i]}");
        }
    }

    var svd = A.SubMatrix(0, input.LineCount, 0, pointIndexes.Count).Svd();
    var resultX = (long)Math.Round(svd.Solve(bx)[GetPointIndex("X")]);
    var resultY = (long)Math.Round(svd.Solve(by)[GetPointIndex("X")]);
    return $"{resultX},{resultY}";
}
