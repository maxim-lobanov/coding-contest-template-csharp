using System.Text;

internal class Solution {
    public void Run(string[] inputLines, StringBuilder output) {
        var p = int.Parse(inputLines[0]);
        var res = p * 10;
        output.AppendLine(res.ToString());
    }
}