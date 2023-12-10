using System.Text;

var solution = new Solution();

var testCases = RunnerHelpers.GetAllTestCases();
foreach (var testCase in testCases)
{
    Console.WriteLine($"Test {testCase.Name} - Running");
    var output = new StringBuilder();
    solution.Run(testCase.Input, output);
    var actualOutput = output.ToString();

    if (actualOutput.Trim() != testCase.ExpectedOutput.Trim())
    {
        Console.WriteLine($"Test {testCase.Name} - Failed");
        Console.WriteLine($"Expected output: {testCase.ExpectedOutput}");
        Console.WriteLine($"Actual output  : {actualOutput}");
        throw new Exception($"One of the tests failed");
    }

    Console.WriteLine($"Test {testCase.Name} - Passed");
    Console.WriteLine();
}

Console.WriteLine($"Running main...");
var mainInputContent = RunnerHelpers.GetMainInputFileContent();
var mainOutput = new StringBuilder();
solution.Run(mainInputContent, mainOutput);
var mainOutputContent = mainOutput.ToString();

Console.WriteLine("Output:");
Console.WriteLine(mainOutputContent);