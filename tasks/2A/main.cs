#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    static int ColorToInd(char c)
    {
        int index = "roygbv".IndexOf(c);
        return index >= 0 ? index : throw new ArgumentException("Invalid color");
    }
    
    int cur = 0;
    foreach (char c in input.Text)
    {
        int target = ColorToInd(c);
        int step = (target - cur % 6 + 6) % 6;
        cur += step == 0 ? 6 : step;
    }
    return cur.ToString();
}
