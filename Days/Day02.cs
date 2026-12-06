

using System.Text;

public static class Day02
{

    private const string Waypoints = "roygbv";
    private const string ReverseWaypoints = "rvbgyo";


    [Expect(Example = 21, Real = 3485)]
    public static long Part1(string input) => ExecuteProgram(input);

    [Expect(Example = 33, Real = 6013)]
    public static long Part2(string input)
        => ExecuteProgram(RearrangeInput(input, BuildFrequency(input)));


    private static long ExecuteProgram(string input) =>
            input.Aggregate(('r', 0), (acc, c) =>
            {
                if (c == acc.Item1) return (c, acc.Item2 + Waypoints.Length);
                var nd = Waypoints.IndexOf(c);
                var od = Waypoints.IndexOf(acc.Item1);
                var traveled = od < nd ? nd - od : Waypoints.Length - od + nd;
                return (c, acc.Item2 + traveled);
            }).Item2;

    private static Dictionary<char, int> BuildFrequency(string input) =>
             input.GroupBy(c => c).Select(g => (g.Key, g.Count())).ToDictionary();
    private static string RearrangeInput(string input, Dictionary<char, int> freq)
    => ReverseWaypoints.Aggregate(new StringBuilder(), (acc, or) =>
    {
        if (freq.TryGetValue(or, out var v)) for (int i = 0; i < v; i++) acc.Append(or);
        return acc;
    }).ToString();

}
