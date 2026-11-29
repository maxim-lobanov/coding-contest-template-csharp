#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var numbers = input.As<long>();
    return numbers.Sum().ToString();
}
