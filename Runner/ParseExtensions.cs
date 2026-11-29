using System.Globalization;

namespace Contest;

public static class ParseExtensions
{
    private static readonly char[] Whitespace = [' ', '\t'];

    // A minus right after a digit is a separator, not a sign: "3-5" → [3, 5], but "x=-3" → [-3]
    private static readonly Regex IntegerRegex = new(@"(?<!\d)-?\d+", RegexOptions.Compiled);
    private static readonly Regex DecimalRegex = new(@"(?<!\d)-?\d+(?:\.\d+)?", RegexOptions.Compiled);

    /// <summary>Parses the whole (trimmed) string: "42".As&lt;int&gt;().</summary>
    public static T As<T>(this string s) where T : IParsable<T> =>
        T.Parse(s.Trim(), CultureInfo.InvariantCulture);

    public static int Int(this string s) => s.As<int>();

    public static long Long(this string s) => s.As<long>();

    public static double Double(this string s) => s.As<double>();

    /// <summary>Splits by whitespace (or given separators), dropping empty tokens: "a  b" → ["a", "b"].</summary>
    public static string[] Tokens(this string s, params char[] separators) =>
        s.Split(
            separators.Length == 0 ? Whitespace : separators,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Splits and parses every token: "1,2,3".Tokens&lt;int&gt;(',') → [1, 2, 3].</summary>
    public static T[] Tokens<T>(this string s, params char[] separators) where T : IParsable<T> =>
        s.Tokens(separators).Select(token => token.As<T>()).ToArray();

    public static int[] Ints(this string s, params char[] separators) => s.Tokens<int>(separators);

    public static long[] Longs(this string s, params char[] separators) => s.Tokens<long>(separators);

    public static double[] Doubles(this string s, params char[] separators) => s.Tokens<double>(separators);

    /// <summary>Extracts all numbers ignoring any other text: "p=3,-4 v=10" → [3, -4, 10].</summary>
    public static int[] Numbers(this string s) => s.Numbers<int>();

    /// <inheritdoc cref="Numbers(string)"/>
    public static T[] Numbers<T>(this string s) where T : IParsable<T>
    {
        var isDecimal = typeof(T) == typeof(double) || typeof(T) == typeof(float) || typeof(T) == typeof(decimal);
        var regex = isDecimal ? DecimalRegex : IntegerRegex;
        return regex.Matches(s).Select(match => match.Value.As<T>()).ToArray();
    }
}
