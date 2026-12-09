#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    static Func<int, int> ParseButton(string button)
    {
        button = button.TrimStart('[').TrimEnd(']');

        if (button == "bksp")
        {
            return x => x / 10;
        }
        else if (button == "oct")
        {
            return x => int.Parse(Convert.ToString(x, 8));
        }
        else if (button.Contains("->"))
        {
            var parts = button.Split("->", 2);
            return x => int.Parse(x.ToString().Replace(parts[0], parts[1]));
        }
        else if (button.StartsWith("*"))
        {
            int num = int.Parse(button.Substring(1));
            return x => x * num;
        }
        else if (button.StartsWith("/"))
        {
            int num = int.Parse(button.Substring(1));
            return x => x / num;
        }
        else
        {
            int num = int.Parse(button);
            return x => x * 10 + num;
        }
    }

    var allButtons = input.Text.Split(" ").Select(x => ParseButton(x));


    var foundOptions = new HashSet<int> { 0 };
    while(true)
    {
        var newOptions = new HashSet<int>();
        foreach (var existingOption in foundOptions)
        {
            foreach(var button in allButtons)
            {
                int newOption = button(existingOption);
                if (newOption.ToString().Length <= 4)
                {
                    newOptions.Add(newOption);
                } 
            }
        }

        if (foundOptions.SetEquals(newOptions))
        {
            break;
        }
        foundOptions = newOptions;
    }

    return foundOptions.Sum().ToString();
}
