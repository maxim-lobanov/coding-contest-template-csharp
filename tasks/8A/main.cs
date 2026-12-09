#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    string seed = input.Lines[0].Tokens<string>(':')[1];
    int passStart = input.Lines[1].Tokens<string>(':')[1].As<int>();
    int passLen = input.Lines[2].Tokens<string>(':')[1].As<int>();

    var passString = seed.ToCharArray().ToList();
    for (int step = 0; passString.Count < passStart + passLen; step++)
    {
        var toCopy = passString.Skip(step).Take(step + 1).ToArray();
        passString.AddRange(toCopy.Reverse());
    }

    var foundPassword = passString.Skip(passStart - 1).Take(passLen).ToArray();
    return new string(foundPassword);
}
