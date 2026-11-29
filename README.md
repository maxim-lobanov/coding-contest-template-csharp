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
    - A sample without `.out` (or with an empty `.out`) is skipped
4. Write the solution in `tasks/1A/main.cs`
5. Run the task
    - `script/run-task 1A` - runs all samples; if all of them pass, runs `main.in` and prints `RESULT`
    - `script/run-task 1A --no-tests` - skips samples and runs only `main.in`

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
    var numbers = input.As<long>();
    return numbers.Sum().ToString();
}
```

- `Solve` receives `Input` and returns the answer as a `string`. A lambda works too: `Solver.Run(input => ...)`.
- Helper methods, records and classes can be declared below `Solve`.
- NuGet packages can be added to a single task with a directive, e.g. `#:package Microsoft.Z3@4.15.4`.
- `Solver.Run` finds input files next to `main.cs`, so the task can be run from any directory.
- `Runner/*.cs` are compiled directly into every task via `Directory.Build.props`, so there is nothing to build separately and "Go to Definition" opens real sources.
- Keep the `#:sdk Microsoft.NET.Sdk` line: without any `#:` directive the C# extension doesn't recognize `main.cs` as a file-based app and shows no errors/IntelliSense for it.

## Input helpers

`Input` - lines of the input file without leading and trailing blank lines (spaces inside lines are preserved):

| Helper | Example |
|---|---|
| `input.Lines`, `input[i]`, `input.Count`, `foreach`, LINQ | `input.Sum(line => line.Int())` |
| `input.Text` | the whole input as a single string |
| `input.As<T>()` | `"10\n20"` → `[10, 20]` (every line is a single value) |
| `input.Rows<T>(separators?)` | `"1 2\n3 4"` → `[[1, 2], [3, 4]]` |
| `input.Blocks()` | sections separated by blank lines, each is an `Input` |
| `input.Grid()` | `char[][]`, `grid[row][col]` |

String extensions (`T` is any `IParsable<T>`: `int`, `long`, `double`, `string`, ...):

| Helper | Example |
|---|---|
| `s.As<T>()`, `s.Int()`, `s.Long()`, `s.Double()` | `" 42 ".Int()` → `42` |
| `s.Tokens(separators?)` | `"a  b"` → `["a", "b"]` (whitespace by default) |
| `s.Tokens<T>(separators?)`, `s.Ints()`, `s.Longs()`, `s.Doubles()` | `"1,2,3".Ints(',')` → `[1, 2, 3]` |
| `s.Numbers()`, `s.Numbers<T>()` | `"p=3,-4 range 5-7"` → `[3, -4, 5, 7]` (all numbers in any text) |

## VS Code

Open any file of a task (`main.cs`, `main.in`, `sample_1.out`, ...) and:

- `Cmd+Shift+B` - **Run current task** (samples + `main.in`)
- `Terminal → Run Task... → Run current task (no tests)` - only `main.in`
- `F5` - **Debug current task** (or **Debug current task (no tests)** in the Run and Debug panel). Exceptions are not caught under the debugger, so it stops right where they are thrown.

## Structure

```
Runner/              Solver, Input, parsing helpers (compiled into every task)
tasks/template/      template for new tasks
tasks/<name>/        main.cs, main.in, sample_N.in, sample_N.out
script/create-task   create a task from template or another task
script/run-task      run a task
```
