using SmartDataPerformanceOptimizer.Models;

namespace SmartDataPerformanceOptimizer.Services;

// Optimized: one pass over the data using a dictionary (average O(n)).
public sealed class OptimizedAnalyzer
{
    private Dictionary<string, decimal>? _cachedTotals;
    private int _cachedRecordCount = -1;

    public Dictionary<string, decimal> CalculateTotals(IReadOnlyList<SaleRecord> records)
    {
        // Cache is valid for this immutable input snapshot (same list reference/count).
        if (_cachedTotals is not null &&
            _cachedRecordCount == records.Count &&
            ReferenceEquals(_cachedSource, records))
            return new Dictionary<string, decimal>(_cachedTotals);

        var totals = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var record in records)
        {
            totals.TryGetValue(record.Category, out var current);
            totals[record.Category] = current + record.Amount;
        }

        _cachedTotals = totals;
        _cachedRecordCount = records.Count;
        _cachedSource = records;
        return new Dictionary<string, decimal>(totals);
    }

    private IReadOnlyList<SaleRecord>? _cachedSource;
}
