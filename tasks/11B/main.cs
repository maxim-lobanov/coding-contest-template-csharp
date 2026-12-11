#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

/*

acc = 10 - acc if acc < 10
acc = 4
6 -> 4

acc = 10 - acc if acc < 10
acc = 15
-5 -> 15
15 -> 15

*/

static string Solve(Input input)
{
    var currentValues = new HashSet<long>() { 2026 };

    foreach (var formula in input.Lines.Reverse())
    {
        var formulaTokens = formula.Tokens(' ');
        var newValues = new HashSet<long>();

        foreach (var val in currentValues)
        {
            if (formulaTokens.Length > 5 && IsConditionTrue(val, formulaTokens[7], formulaTokens[8].As<long>()))
            {
                newValues.Add(ApplyFormula(formulaTokens, val));
            }
            else
            {
                newValues.Add(ApplyFormula(formulaTokens, val));
                newValues.Add(val);
            }
        }

        currentValues = newValues;
    }

    var resultValues = currentValues.Order().ToList();
    DebugOutput.PrintSequence(resultValues);

    return resultValues.Count.ToString();
}

static long ApplyFormula(string[] tokens, long acc)
{
    return tokens.Take(5).ToArray() switch
    {
        ["acc", "=", "acc", "+", string calcValue] => acc - calcValue.As<long>(),
        ["acc", "=", string calcValue, "-", "acc"] => calcValue.As<long>() - acc,
        _ => throw new Exception($"Unknown formula: {string.Join(" ", tokens)}"),
    };
}

static bool IsConditionTrue(long acc, string condSign, long condValue)
{
    return condSign == ">" ? acc > condValue : acc < condValue;
}