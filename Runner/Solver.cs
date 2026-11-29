using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Contest;

public static class Solver
{
    private const string SamplesFlag = "--samples";
    private const string MainFlag = "--main";

    /// <summary>
    /// Runs the solution on every sample_N.in (comparing with sample_N.out) and, if all of them pass, on main.in.
    /// Files are looked up next to the calling main.cs.
    /// Pass --samples to run only samples or --main to run only main.in.
    /// </summary>
    public static void Run(Func<Input, string> solve, [CallerFilePath] string callerFilePath = "")
    {
        var taskDir = Path.GetDirectoryName(callerFilePath)
            ?? throw new InvalidOperationException($"Cannot detect task directory from '{callerFilePath}'");

        var args = Environment.GetCommandLineArgs().Skip(1).ToArray();
        var unknownArgs = args.Where(arg => arg != SamplesFlag && arg != MainFlag).ToArray();
        if (unknownArgs.Length > 0)
        {
            Print(Color.Red, $"Unknown arguments: {string.Join(' ', unknownArgs)}. Supported: {SamplesFlag}, {MainFlag}");
            Environment.ExitCode = 1;
            return;
        }

        // No flags means running both
        var runSamples = args.Contains(SamplesFlag) || !args.Contains(MainFlag);
        var runMain = args.Contains(MainFlag) || !args.Contains(SamplesFlag);

        Print(Color.Cyan, $"=== {Path.GetFileName(taskDir)}");

        if (runSamples && !RunSamples(solve, taskDir))
        {
            Environment.ExitCode = 1;
            return;
        }

        if (runMain && !RunMain(solve, taskDir))
        {
            Environment.ExitCode = 1;
        }
    }

    private static bool RunSamples(Func<Input, string> solve, string taskDir)
    {
        var sampleFiles = Directory.GetFiles(taskDir, "sample_*.in")
            .OrderBy(path => SampleNumber(path))
            .ThenBy(path => path, StringComparer.Ordinal)
            .ToArray();

        if (sampleFiles.Length == 0)
        {
            Print(Color.Yellow, "  WARN    no sample_*.in files found");
        }

        var allPassed = true;
        foreach (var inputPath in sampleFiles)
        {
            var name = Path.GetFileNameWithoutExtension(inputPath);
            var outputPath = Path.ChangeExtension(inputPath, ".out");
            var expected = File.Exists(outputPath) ? Normalize(File.ReadAllText(outputPath)) : "";
            if (expected.Length == 0)
            {
                Print(Color.Yellow, $"  SKIP    {name} (no expected output in {name}.out)");
                continue;
            }

            var result = Execute(solve, new Input(File.ReadAllText(inputPath)));
            if (result.Error is not null)
            {
                allPassed = false;
                Print(Color.Red, $"  FAIL    {name} {FormatElapsed(result.Elapsed)}");
                PrintIndented(result.Error.ToString());
                continue;
            }

            var actual = Normalize(result.Output);
            if (actual == expected)
            {
                Print(Color.Green, $"  PASS    {name} {FormatElapsed(result.Elapsed)}");
            }
            else
            {
                allPassed = false;
                Print(Color.Red, $"  FAIL    {name} {FormatElapsed(result.Elapsed)}");
                PrintIndented($"expected: {expected}");
                PrintIndented($"actual:   {actual}");
            }
        }

        return allPassed;
    }

    private static bool RunMain(Func<Input, string> solve, string taskDir)
    {
        var mainPath = Path.Combine(taskDir, "main.in");
        if (!File.Exists(mainPath))
        {
            Print(Color.Red, $"  ERROR   main.in not found: {mainPath}");
            return false;
        }

        var input = new Input(File.ReadAllText(mainPath));
        if (input.LineCount == 0)
        {
            Print(Color.Red, "  ERROR   main.in is empty");
            return false;
        }

        var result = Execute(solve, input);
        if (result.Error is not null)
        {
            Print(Color.Red, $"  FAIL    main {FormatElapsed(result.Elapsed)}");
            PrintIndented(result.Error.ToString());
            return false;
        }

        Print(Color.Blue, $"  RESULT  {result.Output} {FormatElapsed(result.Elapsed)}");
        return true;
    }

    private static (string Output, Exception? Error, TimeSpan Elapsed) Execute(Func<Input, string> solve, Input input)
    {
        var stopwatch = Stopwatch.StartNew();

        // Let exceptions propagate under the debugger, so it breaks right where they are thrown
        if (Debugger.IsAttached)
        {
            return (solve(input), null, stopwatch.Elapsed);
        }

        try
        {
            return (solve(input), null, stopwatch.Elapsed);
        }
        catch (Exception ex)
        {
            return ("", ex, stopwatch.Elapsed);
        }
    }

    private static string Normalize(string text) => text.ReplaceLineEndings("\n").Trim();

    private static int SampleNumber(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        return int.TryParse(name["sample_".Length..], out var number) ? number : int.MaxValue;
    }

    private static string FormatElapsed(TimeSpan elapsed) =>
        elapsed.TotalSeconds >= 1 ? $"({elapsed.TotalSeconds:0.00} s)" : $"({elapsed.TotalMilliseconds:0} ms)";

    private enum Color
    {
        Red = 31,
        Green = 32,
        Yellow = 33,
        Blue = 34,
        Cyan = 36,
    }

    private static readonly bool UseColors = Environment.GetEnvironmentVariable("NO_COLOR") is null;

    private static void Print(Color color, string text) =>
        Console.WriteLine(UseColors ? $"\e[{(int)color}m{text}\e[0m" : text);

    private static void PrintIndented(string text)
    {
        foreach (var line in text.ReplaceLineEndings("\n").Split('\n'))
        {
            Console.WriteLine($"          {line}");
        }
    }
}
