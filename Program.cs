using System.Reflection;
using System.Text.RegularExpressions;

// dotnet run -- 2          everything for day 2
// dotnet run -- 2 ex1      part 1 on the example   (also: ex2, real1, real2)
// dotnet run -- 2 ex1.2    part 1 on the second example of a multi-example file

var day = Type.GetType($"Day{int.Parse(args[0]):00}") ?? throw new Exception($"No Day{args[0]} class");
var only = args.ElementAtOrDefault(1);

foreach (var part in new[] { 1, 2 })
foreach (var (name, suffix) in new[] { ($"ex{part}", ".example"), ($"real{part}", "") })
{
    if (only is not null && only != name && !only.StartsWith($"{name}.")) continue;

    var method = day.GetMethod($"Part{part}")!;
    var expect = method.GetCustomAttribute<ExpectAttribute>() ?? new ExpectAttribute();
    var isExample = name.StartsWith("ex");
    if (isExample ? expect.SkipExample : expect.SkipReal)
    {
        Console.WriteLine($"{name,-5} skipped");
        continue;
    }

    var file = $"inputs/{day.Name.ToLower()}{suffix}.txt";
    if (!File.Exists(Path.Combine(AppContext.BaseDirectory, file)))
    {
        Console.WriteLine($"{name,-5} {file} missing");
        continue;
    }
    var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)).Replace("\r\n", "\n").TrimEnd('\n');

    // An example file can hold several examples, separated by a line containing only "---".
    // A "---part2" line splits the file in two: the examples above it are for part 1 only,
    // the ones below it for part 2 only. Without it, both parts share all the examples.
    string[] inputs = [text];
    if (isExample)
    {
        var perPart = Regex.Split(text, "^---part2$", RegexOptions.Multiline);
        var own = perPart[perPart.Length > 1 ? part - 1 : 0].Trim('\n');
        inputs = perPart.Length > 1 && own == "" ? [] : [.. own.Split("\n---\n").Select(s => s.Trim('\n'))];
    }
    var expected = isExample ? expect.ExampleValues : [expect.RealValue];
    if (inputs.Length == 0 && expected.Length == 0)
    {
        Console.WriteLine($"{name,-5} no part {part} examples in {file}");
        continue;
    }
    var numbered = inputs.Length > 1 || expected.Length > 1;

    for (var i = 0; i < Math.Max(inputs.Length, expected.Length); i++)
    {
        var label = numbered ? $"{name}.{i + 1}" : name;
        if (only is not null && only != name && only != label) continue;

        var want = i < expected.Length ? expected[i] : default;
        if (want.Skip)
            Console.WriteLine($"{label,-5} skipped");
        else if (i >= inputs.Length)
            Console.WriteLine($"{label,-5} ✗ expected {want.Value}, but {file} has only {inputs.Length} example(s) for part {part}");
        else
        {
            var result = Convert.ToInt64(method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, [inputs[i]], null));
            Console.WriteLine($"{label,-5} {result,-15} " + (
                want.Value is null ? "?" :
                want.Value == result ? "✓" :
                $"✗ expected {want.Value}"));
        }
    }
}

// Not set (the default): run and print "?".  Skip: don't run.  A value: run and check.
public readonly record struct Expectation(bool Skip, long? Value)
{
    public static Expectation From(object? value) => new(value is null, value is null ? null : Convert.ToInt64(value));
}

[AttributeUsage(AttributeTargets.Method)]
public class ExpectAttribute : Attribute
{
    // Attribute properties can't be long?, so they're typed object to let `Real = null` compile.
    // Not set: run and print "?".  null: skip the case.  A number: run and check.
    //
    // Example can also be an array, one entry per "---"-separated example in the file,
    // where a null entry skips just that example:
    //   [Expect(Example = new[] { 21, 33 })]
    //   [Expect(Example = new object?[] { 21, null })]
    // Examples beyond the end of the array (or beyond a single number) run and print "?".
    public Expectation[] ExampleValues { get; private set; } = [];
    public Expectation RealValue { get; private set; }
    public bool SkipExample { get; private set; }
    public bool SkipReal => RealValue.Skip;

    public object? Example
    {
        get => ExampleValues;
        set
        {
            SkipExample = value is null;
            ExampleValues = value switch
            {
                null => [],
                Array values => [.. values.Cast<object?>().Select(Expectation.From)],
                _ => [Expectation.From(value)],
            };
        }
    }

    public object? Real
    {
        get => RealValue.Value;
        set => RealValue = Expectation.From(value);
    }
}
