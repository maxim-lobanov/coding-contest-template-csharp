using System.Runtime.CompilerServices;

internal record TestCase(string Name, string[] Input, string ExpectedOutput);

internal static class RunnerHelpers
{
    public static IList<TestCase> GetAllTestCases()
    {
        return GetAllTestFiles().Select(x => 
        {
            var inputFile = $"{x}.in";
            var outputFile = $"{x}.out";

            if (!Path.Exists(inputFile))
            {
                throw new ArgumentException($"Input file doesn't exist on path {inputFile}");
            }

            if (!Path.Exists(outputFile))
            {
                throw new ArgumentException($"Output file doesn't exist on path {outputFile}");
            }

            return new TestCase(
                Name: Path.GetFileNameWithoutExtension(x),
                Input: File.ReadAllLines(inputFile),
                ExpectedOutput: File.ReadAllText(outputFile)
            );
        }).ToList();
    }

    public static string[] GetMainInputFileContent()
    {
        var mainInputFilePath = GetMainInputFilePath();
        return File.ReadAllLines(mainInputFilePath);
    }

    private static string GetMainInputFilePath()
    {
        var testsFolderPath = GetTestsFolder();
        var mainInputPath = Path.Join(testsFolderPath, "main.in");
        if (!Path.Exists(mainInputPath))
        {
            throw new ArgumentException($"Main input file doesn't exist on path {mainInputPath}");
        }

        return mainInputPath;
    }

    private static IList<string> GetAllTestFiles()
    {
        var testsFolderPath = GetTestsFolder();
        return Directory.EnumerateFiles(testsFolderPath, "test?.in").Select(x => Path.Join(testsFolderPath, Path.GetFileNameWithoutExtension(x))).ToList();
    }

    private static string GetTestsFolder([CallerFilePath] string runnerHelperFilePath = "")
    {
        var projectRoot = Directory.GetParent(runnerHelperFilePath)?.FullName;
        var testsFolderPath = Path.Join(projectRoot, "tests");
        if (!Path.Exists(testsFolderPath))
        {
            throw new ArgumentException($"Failed to locate 'tests' folder on path {testsFolderPath}");
        }

        return testsFolderPath;
    }
}