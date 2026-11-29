using System.Globalization;

namespace Contest;

public static class ParseExtensions
{
    private static readonly char[] Whitespace = [' ', '\t'];

    /// <summary>Parses the whole (trimmed) string: "42".As&lt;int&gt;().</summary>
    public static T As<T>(this string s) where T : IParsable<T> =>
        T.Parse(s.Trim(), CultureInfo.InvariantCulture);

    /// <summary>Splits by whitespace (or given separators), dropping empty tokens: "a  b" → ["a", "b"].</summary>
    public static string[] Tokens(this string s, params char[] separators) =>
        s.Split(
            separators.Length == 0 ? Whitespace : separators,
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    /// <summary>Splits and parses every token: "1,2,3".Tokens&lt;int&gt;(',') → [1, 2, 3].</summary>
    public static T[] Tokens<T>(this string s, params char[] separators) where T : IParsable<T> =>
        s.Tokens(separators).Select(token => token.As<T>()).ToArray();
}
