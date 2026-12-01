using System.Reflection;

[assembly: CaptureConsole]

public class Tests
{
    [Theory]
    [InlineData(typeof(Day01), 186276)]
    public void Part1Example(Type day, long expected) => Check(day, "Part1", "example", expected);

    [Theory]
    [InlineData(typeof(Day01), 138371296)]
    public void Part1Test(Type day, long expected) => Check(day, "Part1", null, expected);

    [Theory]
    [InlineData(typeof(Day01), 193050)]
    public void Part2Example(Type day, long expected) => Check(day, "Part2", "example", expected);

    [Theory]
    [InlineData(typeof(Day01), 445611491)]
    public void Part2Test(Type day, long expected) => Check(day, "Part2", null, expected);

    static void Check(Type day, string part, string? suffix, long expected)
    {
        var file = day.Name.ToLowerInvariant() + (suffix is null ? "" : "." + suffix) + ".txt";
        var path = Path.Combine(AppContext.BaseDirectory, "inputs", file);
        if (!File.Exists(path)) Assert.Skip($"inputs/{file} missing");
        var input = File.ReadAllText(path).Replace("\r\n", "\n").TrimEnd('\n');

        var method = day.GetMethod(part, BindingFlags.Public | BindingFlags.Static)
                     ?? throw new Exception($"{day.Name} has no static {part}(string)");
        var result = method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, [input], null);

        Assert.Equal(expected, Convert.ToInt64(result));
    }
}
