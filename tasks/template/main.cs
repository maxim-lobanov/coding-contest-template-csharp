#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var numbers = input.EachLineAs<long>();
    return numbers.Sum().ToString();
}
