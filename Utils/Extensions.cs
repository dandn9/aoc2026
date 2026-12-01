using System.Text.RegularExpressions;

public static class Extensions
{
    public static string[] Lines(this string s) => s.Split('\n');

    public static string[] Blocks(this string s) => s.Split("\n\n");

}
