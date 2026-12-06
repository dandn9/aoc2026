
using DomainFunc = System.Func<Vec2, string, System.Collections.Generic.IEnumerable<Vec2>>;

public static class Day03
{
    [Expect(Example = new[] { 1, 1, 2, 2, 5, 30 }, Real = 275)]
    public static long Part1(string input)
        => IterateMap(input, BuildTreeMap(input), Domain1);

    [Expect(Example = new[] { 1, 1, 1, 196, 5, 6 })]
    public static long Part2(string input)
        => IterateMap(input, BuildTreeMap(input), Domain2);


    private static long IterateMap(string input, HashSet<Vec2> treeMap, DomainFunc domainFunc)
    =>

        Enumerable.Range(0, MapSize(input) - 1).Aggregate(0L, (c, y) =>
            c + Enumerable.Range(0, MapSize(input) - 1).Sum(x => CountRectangles(input, treeMap, new(x, y), domainFunc)));

    private static long CountRectangles(string input, HashSet<Vec2> treeMap, Vec2 start, DomainFunc func) =>
    func(start, input).Sum(p2 => ContainsRectangle(start, p2, treeMap));



    private static int ContainsRectangle(Vec2 p1, Vec2 p2, HashSet<Vec2> treeMap)
    {
        var distanceVec = new Vec2(p2.X - p1.X, p2.Y - p1.Y);
        var oppositeVec = new Vec2(-distanceVec.Y, distanceVec.X);
        return treeMap.Contains(p1) && treeMap.Contains(p2) && treeMap.Contains(p1 + oppositeVec) && treeMap.Contains(p2 + oppositeVec) ? 1 : 0;

    }
    private static int MapSize(string input) => input.Lines().Length;
    private static HashSet<Vec2> BuildTreeMap(string input) =>
         [.. input.Lines().SelectMany((line, y) => line.Select((ch, x) => (ch, new Vec2(x, y))).Where(t => t.ch == '#')).Select(t => t.Item2)];



    private static DomainFunc Domain1 = (start, input) => Enumerable.Sequence(start.X + 1, MapSize(input), 1).Select(nx => new Vec2(nx, start.Y));
    // Look for P2 also below P1
    private static readonly DomainFunc Domain2 = (start, input) => Domain1(start, input)
                                                                    .Concat(
                                                                    Enumerable
                                                                    .Sequence(start.Y + 1, MapSize(input), 1)
                                                                    .SelectMany(y => Enumerable.Range(0, MapSize(input)).Select(x => new Vec2(x, y))).Where(p => p.X > start.X));
}
