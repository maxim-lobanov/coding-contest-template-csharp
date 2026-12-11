namespace Contest;

public static class DebugOutput
{
    /// <summary>Prints a sequence in a single line to standard output.</summary>
    public static void PrintSequence<T>(IEnumerable<T> values, string? label = null)
    {
        string prefix = (label != null) ? $"{label}: " : string.Empty;
        string valuesStr = string.Join(", ", values);

        Console.WriteLine($"{prefix}{valuesStr}");
    }

    /// <summary>Prints each row of a char grid on its own line, preserving spaces.</summary>
    public static void PrintGrid(char[][] grid, string? label = null)
    {
        if (label != null)
        {
            Console.WriteLine($"{label}:");
        }
        foreach (var row in grid)
        {
            Console.WriteLine(row);
        }
    }

    /// <summary>Prints comma-separated matrix rows between bracket lines.</summary>
    public static void PrintMatrix<T>(T[][] matrix, string? label = null)
    {
        string prefix = (label != null) ? $"{label}: " : string.Empty;

        Console.WriteLine($"{prefix}[");
        foreach (var row in matrix)
        {
            Console.WriteLine(string.Join(", ", row));
        }
        Console.WriteLine(']');
    }
}
