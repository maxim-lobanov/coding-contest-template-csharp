#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    long acc = 2026;

    foreach (var formula in input.Lines)
    {
        var formulaTokens = formula.Tokens(' ');
        acc = ApplyFormula(formulaTokens, acc);
    }

    return acc.ToString();
}

static long ApplyFormula(string[] tokens, long acc)
{
    return tokens.ToArray() switch
    {
        ["acc", "=", "acc", "+", string calcValue] => acc + calcValue.As<long>(),
        ["acc", "=", "acc", "+", string calcValue, "if", "acc", string condSign, string condValue] => IsConditionTrue(acc, condSign, condValue.As<long>()) ? acc + calcValue.As<long>() : acc,
        ["acc", "=", string calcValue, "-", "acc"] => calcValue.As<long>() - acc,
        ["acc", "=", string calcValue, "-", "acc", "if", "acc", string condSign, string condValue] => IsConditionTrue(acc, condSign, condValue.As<long>()) ? calcValue.As<long>() - acc : acc,
        _ => throw new Exception($"Unknown formula: {string.Join(" ", tokens)}"),
    };
}

static bool IsConditionTrue(long acc, string condSign, long condValue)
{
    return condSign == ">" ? acc > condValue : acc < condValue;
}