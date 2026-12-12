using SmartDataPerformanceOptimizer.Models;

namespace SmartDataPerformanceOptimizer.Services;

// Baseline: scans the full dataset once for every category (repeated work).
public static class BaselineAnalyzer
{
    public static Dictionary<string, decimal> CalculateTotals(
        IReadOnlyList<SaleRecord> records,
        IReadOnlyCollection<string> categories)
    {
        var result = new Dictionary<string, decimal>();

        foreach (var category in categories)
        {
            decimal total = 0;
            foreach (var record in records)
            {
                if (record.Category == category)
                    total += record.Amount;
            }
            result[category] = total;
        }

        return result;
    }
}
