#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
   
    var formulas = input.Lines.Select(line => line.Split(" ", 2)).GroupBy(parts => parts[0]).ToDictionary(group => group.Key, group => group.First()[1]);
    var cache = new Dictionary<string, Point>();

    Point CalculateValue(string key)
    {
        if (cache.TryGetValue(key, out Point? value))
        {
            return value;
        }

        string formula = formulas[key];
        var formulaParts = formula.Tokens<string>(' ', ',');
        Point result;
    
        if (formulaParts.Length == 5 && formulaParts[1] == "between")
        {
            var p1 = CalculateValue(formulaParts[2]);
            var p2 = CalculateValue(formulaParts[4]);
            result = new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
        }
        else if (formulaParts.Length == 4 && formulaParts[1] == "at")
        {
            result = new Point(formulaParts[2].As<int>(), formulaParts[3].As<int>());
        }
        else if (formulaParts.Length == 5 && formulaParts[3] == "from")
        {
            var p = CalculateValue(formulaParts[4]);
            result = new Point(p.X + formulaParts[1].As<int>(), p.Y + formulaParts[2].As<int>());
        }
        else
        {
            throw new FormatException($"Unknown formula: {formula}");
        }

        cache[key] = result;
        return result;
    }

    var result = CalculateValue("SHOVEL");
    return $"{result.X},{result.Y}";
}

record Point (int X, int Y) {}
