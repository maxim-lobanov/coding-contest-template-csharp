#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    string seed = input.Lines[0].Tokens<string>(':')[1];
    long passStart = input.Lines[1].Tokens<string>(':')[1].As<long>();
    long passLen = input.Lines[2].Tokens<string>(':')[1].As<long>();

    var precalc = new List<long>();
    precalc.Add(seed.Length);
    for (int i = 0; precalc[i] < passStart + passLen; i++)
    {
        precalc.Add(precalc[i] + i + 1);
    }

    long GetSeedPosition(long num)
    {
        while (num >= seed.Length)
        {
            int ind = precalc.FindLastIndex(x => x <= num);
            long added = precalc[ind + 1] - precalc[ind];

            long numPos = added - (num - precalc[ind]) - 1;
            num = added + numPos - 1;
        }

        return num;
    }

    string result = string.Empty;
    for (long num = passStart; num < passStart + passLen; num++)
    {
        int seedInd = (int)GetSeedPosition(num - 1);
        result += seed[seedInd];
    }

 
    return result;
}

// 5 -> 6 - > 8 -> 11 -> 15 -> 20

/*
0123456789
abcdeacb                precalc[i] = 8
  ^^^   vvv
abcdeacbedc             precalc[i+1] = 11
0123456789
*/