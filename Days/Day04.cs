
public static class Day04
{
    // I Wish there was an elegant way to only compute the number of instructions without actually knowing them, but i cant really figure it out for all cases
    [Expect(Example = 16, Real = 8039)]
    public static long Part1(string input)
        => input.Lines().Sum(line => FindPermutation(BuildContraints(line), line));

    [Expect(Example = 16, Real = null)]
    public static long Part2(string input)
        => FindPermutation(BuildContraints(string.Concat(input.Lines())), string.Concat(input.Lines()));

    private static int FindPermutation(HashSet<char> contraints, string input)
    {
        // if (input != "?rv") return 1;
        string start = string.Concat(input.TakeWhile(ch => ch != '?'));
        Queue<string> combinations = new([""]);
        input.Dump();
        while (combinations.Count > 0)
        {
            // combinations.Dump();
            int size = combinations.Count;
            for (int i = 0; i < size; i++)
            {
                var combination = combinations.Dequeue();
                // if (input == "?rv" && combination.Length >= 3) return 1;
                bool isSolution = true;
                for (int k = 0; k < input.Length; k++)
                {
                    if (combination.Length == 0 || (input[k] != combination[k % combination.Length] && input[k] != '?'))
                    {
                        isSolution = false;
                        break;
                    }
                }
                if (isSolution)
                {
                    // Console.WriteLine("Solution");
                    // combination.Dump();
                    return combination.Length;
                }

                foreach (var contraint in contraints)
                {
                    combinations.Enqueue(combination + contraint);
                }
            }
        }
        return 1;




    }

    private static HashSet<char> BuildContraints(string input) => [.. input.Where(c => c != '?')];

}
