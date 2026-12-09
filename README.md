# coding-contest-template-csharp

A C# template for Advent of Code–style contests. Every task is a standalone [.NET 10 file-based app](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps): a single `main.cs` with your solution plus input files next to it. No project files per task, no boilerplate.

## Requirements

- .NET SDK 10+
- VS Code with the [C#](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp) extension (recommended automatically when you open the folder)

## Quick Start

1. Create a new task
    - `script/create-task 1A` - creates `tasks/1A` from `tasks/template`
    - `script/create-task 1B --from 1A` - creates `tasks/1B` as a copy of `tasks/1A` (solution, samples and `main.in`)
2. Put your puzzle input to `main.in`
3. Put samples to `sample_1.in` and expected answer to `sample_1.out`
    - Add more samples if necessary: `sample_2.in / sample_2.out`, ..., `sample_N.in / sample_N.out`
    - `script/create-samples 1A 3` - creates the missing empty files so that `tasks/1A` has samples 1..3 (existing files are kept)
    - A sample without `.out` (or with an empty `.out`) is skipped
4. Write the solution in `tasks/1A/main.cs`
5. Run the task
    - `script/run-task 1A` - runs all samples; if all of them pass, runs `main.in` and prints `RESULT`
    - `script/run-task 1A -s` (`--samples`) - runs only samples
    - `script/run-task 1A -m` (`--main`) - runs only `main.in`

```
=== 1A
  PASS    sample_1 (1 ms)
  PASS    sample_2 (0 ms)
  RESULT  1168 (3 ms)
```

## Solution

```cs
#:sdk Microsoft.NET.Sdk

Solver.Run(Solve);

static string Solve(Input input)
{
    var numbers = input.EachLineAs<long>();
    return numbers.Sum().ToString();
}
```

- `Solve` gets the input and returns the answer as a `string`.
- Put helper methods, records and classes below `Solve`.
- Add NuGet packages per task: `#:package Microsoft.Z3@4.15.4`.
- Keep the `#:sdk Microsoft.NET.Sdk` line, otherwise VS Code shows no IntelliSense for the file.

## Input helpers

`Input` - lines of the input file without leading and trailing blank lines (spaces inside lines are preserved):

| Helper | Example |
|---|---|
| `input.Lines`, `input[i]`, `input.LineCount`, `foreach`, LINQ | `input.Sum(line => line.As<int>())` |
| `input.Text` | the whole input as a single string |
| `input.EachLineAs<T>()` | `"10\n20"` → `[10, 20]` (every line is a single value) |
| `input.EachLineTokens<T>(separators?)` | `"1 2\n3 4"` → `[[1, 2], [3, 4]]` |
| `input.Blocks()` | sections separated by blank lines, each is an `Input` |
| `input.Grid()` | `char[][]`, `grid[row][col]` |

String extensions (`T` is any `IParsable<T>`: `int`, `long`, `double`, `string`, ...):

| Helper | Example |
|---|---|
| `s.As<T>()` | `" 42 ".As<int>()` → `42` |
| `s.Tokens(separators?)` | `"a  b"` → `["a", "b"]` (whitespace by default) |
| `s.Tokens<T>(separators?)` | `"1,2,3".Tokens<int>(',')` → `[1, 2, 3]` |

## Debug output

The `DebugOutput` helpers write to standard output. The runner still checks the string returned by `Solve`.

| Helper | Example |
|---|---|
| `DebugOutput.PrintSequence(values)` | `DebugOutput.PrintSequence(path)` → `[2, 4, 6]` |
| `DebugOutput.PrintGrid(grid)` | `DebugOutput.PrintGrid(input.Grid())` prints each row without separators, preserving spaces |
| `DebugOutput.PrintMatrix(matrix)` | `DebugOutput.PrintMatrix(distances)` prints comma-separated values in each row, with `[` and `]` on their own lines |

## VS Code

Open any file of a task (`main.cs`, `main.in`, `sample_1.out`, ...) and:

- `Cmd+Shift+B` - **Run current task** (samples + `main.in`)
- `Terminal → Run Task... → Run samples / Run main` - only samples / only `main.in`
- `F5` - debug the current task: pick **Debug samples** or **Debug main** in the Run and Debug panel. The debugger stops right where an exception is thrown.

## Structure

```
Runner/              Solver, Input, parsing helpers (compiled into every task)
tasks/template/      template for new tasks
tasks/<name>/        main.cs, main.in, sample_N.in, sample_N.out
script/create-task   create a task from template or another task
script/run-task      run a task
```
