#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var numbers = input.EachLineAs<long>();
    return numbers.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Aggregate(1L, (acc, x) => acc * x.Key).ToString();
}

