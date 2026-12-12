using System.Diagnostics;
using SmartDataPerformanceOptimizer.Services;
using SmartDataPerformanceOptimizer.Tests;

const int recordCount = 100_000;
const int repetitions = 5;

Console.WriteLine("C# Smart Data Processing and Performance Optimization");
Console.WriteLine($"Dataset: {recordCount:N0} generated sales records");
Console.WriteLine("Run configuration: Release is recommended.");
SelfTests.Run();

var records = DatasetFactory.Create(recordCount);
var categories = records.Select(r => r.Category).Distinct().ToArray();

// Verify equivalence before timing.
var expected = BaselineAnalyzer.CalculateTotals(records, categories);
var verification = new OptimizedAnalyzer().CalculateTotals(records);
if (expected.Count != verification.Count ||
    expected.Any(pair => !verification.TryGetValue(pair.Key, out var value) || value != pair.Value))
    throw new InvalidOperationException("Correctness check failed; benchmark stopped.");

var baseline = Measure("Baseline", repetitions, () =>
    BaselineAnalyzer.CalculateTotals(records, categories));

// A new analyzer per invocation ensures every measured call is a true first pass.
var optimized = Measure("Optimized (first pass)", repetitions, () =>
    new OptimizedAnalyzer().CalculateTotals(records));

// Prime the cache outside the measured section, then measure repeated cached requests.
var cachedAnalyzer = new OptimizedAnalyzer();
cachedAnalyzer.CalculateTotals(records);
var cached = Measure("Optimized (cached)", repetitions, () =>
    cachedAnalyzer.CalculateTotals(records));

Console.WriteLine();
Console.WriteLine("Results (measured on this machine):");
Print(baseline);
Print(optimized);
Print(cached);

var reportDir = Path.Combine(AppContext.BaseDirectory, "Reports");
Directory.CreateDirectory(reportDir);
var csvPath = Path.Combine(reportDir, "BenchmarkResults.csv");
await using (var writer = new StreamWriter(csvPath, false))
{
    await writer.WriteLineAsync("Scenario,AverageMilliseconds,AverageAllocatedBytes,Repetitions,DatasetRecords");
    await writer.WriteLineAsync($"{baseline.Name},{baseline.AverageMs:F3},{baseline.AverageBytes},{repetitions},{recordCount}");
    await writer.WriteLineAsync($"{optimized.Name},{optimized.AverageMs:F3},{optimized.AverageBytes},{repetitions},{recordCount}");
    await writer.WriteLineAsync($"{cached.Name},{cached.AverageMs:F3},{cached.AverageBytes},{repetitions},{recordCount}");
}
Console.WriteLine($"Benchmark CSV saved to: {csvPath}");

static Measurement Measure(string name, int repetitions, Action action)
{
    action(); // warm-up is excluded from the recorded repetitions
    var elapsedTotal = 0d;
    long allocatedTotal = 0;

    for (int i = 0; i < repetitions; i++)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        long beforeBytes = GC.GetTotalAllocatedBytes(true);
        var stopwatch = Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        long afterBytes = GC.GetTotalAllocatedBytes(true);

        elapsedTotal += stopwatch.Elapsed.TotalMilliseconds;
        allocatedTotal += Math.Max(0, afterBytes - beforeBytes);
    }

    return new Measurement(name, elapsedTotal / repetitions, allocatedTotal / repetitions);
}

static void Print(Measurement m) =>
    Console.WriteLine($"- {m.Name}: {m.AverageMs:F3} ms; {m.AverageBytes:N0} allocated bytes (average)");

record Measurement(string Name, double AverageMs, long AverageBytes);
