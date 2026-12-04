#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    static int SolveBarcode(string code)
    {
        char[] chars = new char[code.Length];
        for (int size = 1; size <= code.Length; size++)
        {
            Array.Fill(chars, '?');
            
            bool valid = true;
            for (int i = 0; i < code.Length && valid; i++)
            {
                int j = i % size;
                if (chars[j] == '?')
                {
                    chars[j] = code[i];
                }
                else if (code[i] == '?')
                {
                    // still valid
                }
                else
                {
                    valid = code[i] == chars[j];   
                }
            }

            if (valid)
            {
                return size;
            }
        }

        return int.MaxValue;
    }

    int result = 0;
    foreach(var line in input.Lines)
    {
        result += SolveBarcode(line);
    }

    return result.ToString();
}
