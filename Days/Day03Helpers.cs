internal static class Day03Helpers
{


    private static readonly Func<Vec2, Vec2, HashSet<Vec2>, int> ContainsRectangle = (p1, p2, treeMap) =>
    {
        var distanceVec = new Vec2(p2.X - p1.X, p2.Y - p1.Y);
        var oppositeVec = new Vec2(-distanceVec.Y, distanceVec.X);
        return treeMap.Contains(p1) && treeMap.Contains(p2) && treeMap.Contains(p1 + oppositeVec) && treeMap.Contains(p2 + oppositeVec) ? 1 : 0;

    };
}