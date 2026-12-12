using SmartDataPerformanceOptimizer.Models;
using SmartDataPerformanceOptimizer.Services;

namespace SmartDataPerformanceOptimizer.Tests;

public static class SelfTests
{
    public static void Run()
    {
        var records = new List<SaleRecord>
        {
            new(1, 10, "Books", 12.50m, DateTime.UtcNow),
            new(2, 11, "Books", 7.50m, DateTime.UtcNow),
            new(3, 12, "Sports", 20m, DateTime.UtcNow)
        };
        var categories = new[] { "Books", "Sports" };
        var baseline = BaselineAnalyzer.CalculateTotals(records, categories);
        var optimized = new OptimizedAnalyzer().CalculateTotals(records);

        if (baseline["Books"] != 20m || baseline["Sports"] != 20m)
            throw new Exception("Baseline correctness test failed.");
        if (optimized["Books"] != baseline["Books"] ||
            optimized["Sports"] != baseline["Sports"])
            throw new Exception("Optimized output does not match baseline.");

        Console.WriteLine("PASS: totals and baseline/optimized equivalence.");
    }
}
