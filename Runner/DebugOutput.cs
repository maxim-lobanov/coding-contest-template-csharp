namespace Contest;

public static class DebugOutput
{
    /// <summary>Prints a sequence in a single line to standard output.</summary>
    public static void PrintSequence<T>(IEnumerable<T> values) =>
        Console.WriteLine($"[{string.Join(", ", values)}]");

    /// <summary>Prints each row of a char grid on its own line, preserving spaces.</summary>
    public static void PrintGrid(char[][] grid)
    {
        foreach (var row in grid)
        {
            Console.WriteLine(row);
        }
    }

    /// <summary>Prints comma-separated matrix rows between bracket lines.</summary>
    public static void PrintMatrix<T>(T[][] matrix)
    {
        Console.WriteLine('[');
        foreach (var row in matrix)
        {
            Console.WriteLine(string.Join(", ", row));
        }
        Console.WriteLine(']');
    }
}
