using System.Collections;

namespace Contest;

/// <summary>
/// Task input: lines without leading and trailing blank lines.
/// Spaces inside lines are preserved (some tasks depend on column alignment).
/// </summary>
public sealed class Input : IReadOnlyList<string>
{
    public Input(string text)
        : this(text.ReplaceLineEndings("\n").Split('\n'))
    {
    }

    private Input(string[] lines)
    {
        var start = 0;
        while (start < lines.Length && string.IsNullOrWhiteSpace(lines[start]))
        {
            start++;
        }

        var end = lines.Length;
        while (end > start && string.IsNullOrWhiteSpace(lines[end - 1]))
        {
            end--;
        }

        Lines = lines[start..end];
    }

    public string[] Lines { get; }

    public string Text => string.Join('\n', Lines);

    public int LineCount => Lines.Length;

    int IReadOnlyCollection<string>.Count => LineCount;

    public string this[int index] => Lines[index];

    /// <summary>Parses every line as a single value: "10\n20" → [10, 20].</summary>
    public T[] EachLineAs<T>() where T : IParsable<T> => Lines.Select(line => line.As<T>()).ToArray();

    /// <summary>Parses every line as an array of tokens: "1 2\n3 4" → [[1, 2], [3, 4]].</summary>
    public T[][] EachLineTokens<T>(params char[] separators) where T : IParsable<T> =>
        Lines.Select(line => line.Tokens<T>(separators)).ToArray();

    /// <summary>Splits input into sections separated by one or more blank lines.</summary>
    public Input[] Blocks()
    {
        var blocks = new List<Input>();
        var current = new List<string>();
        foreach (var line in Lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (current.Count > 0)
                {
                    blocks.Add(new Input(current.ToArray()));
                    current.Clear();
                }
            }
            else
            {
                current.Add(line);
            }
        }

        if (current.Count > 0)
        {
            blocks.Add(new Input(current.ToArray()));
        }

        return blocks.ToArray();
    }

    /// <summary>Returns input as a mutable char matrix: grid[row][col].</summary>
    public char[][] Grid() => Lines.Select(line => line.ToCharArray()).ToArray();

    public IEnumerator<string> GetEnumerator() => ((IEnumerable<string>)Lines).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => Text;
}
