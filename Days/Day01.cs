using G = System.Linq.IGrouping<int, int>;

public static class Day01
{
    [Expect(Example = 186276, Real = 138371296)]
    public static long Part1(string input)
        => Solve(input, g => g.OrderByDescending(g => g.Count()));


    [Expect(Example = 193050, Real = 445611491)]
    public static long Part2(string input)
        => Solve(input, g => g.OrderBy(g => g.Count()));


    private static long Solve(string input, Func<IEnumerable<G>, IEnumerable<G>> order)
        =>
         order(input.Lines().Select(int.Parse).GroupBy(n => n))
         .Take(3)
         .Select(g => g.Key)
         .Aggregate(1, (acc, v) => acc * v);

}
