using System.Reflection;

// dotnet run -- 2          everything for day 2
// dotnet run -- 2 ex1      part 1 on the example   (also: ex2, real1, real2)

var day = Type.GetType($"Day{int.Parse(args[0]):00}") ?? throw new Exception($"No Day{args[0]} class");
var only = args.ElementAtOrDefault(1);

foreach (var part in new[] { 1, 2 })
foreach (var (name, suffix) in new[] { ($"ex{part}", ".example"), ($"real{part}", "") })
{
    if (only is not null && only != name) continue;

    var method = day.GetMethod($"Part{part}")!;
    var expect = method.GetCustomAttribute<ExpectAttribute>();
    var isExample = name.StartsWith("ex");
    var expected = isExample ? expect?.ExampleValue : expect?.RealValue;
    if (isExample ? expect?.SkipExample == true : expect?.SkipReal == true)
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
    var input = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, file)).Replace("\r\n", "\n").TrimEnd('\n');

    var result = Convert.ToInt64(method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, [input], null));
    Console.WriteLine($"{name,-5} {result,-15} " + (
        expected is null ? "?" :
        expected == result ? "✓" :
        $"✗ expected {expected}"));
}

[AttributeUsage(AttributeTargets.Method)]
public class ExpectAttribute : Attribute
{
    // Attribute properties can't be long?, so they're typed object to let `Real = null` compile.
    // Not set: run and print "?".  null: skip the case.  A number: run and check.
    public long? ExampleValue { get; private set; }
    public long? RealValue { get; private set; }
    public bool SkipExample { get; private set; }
    public bool SkipReal { get; private set; }

    public object? Example
    {
        get => ExampleValue;
        set => (ExampleValue, SkipExample) = (value is null ? null : Convert.ToInt64(value), value is null);
    }

    public object? Real
    {
        get => RealValue;
        set => (RealValue, SkipReal) = (value is null ? null : Convert.ToInt64(value), value is null);
    }
}
