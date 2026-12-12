using SmartDataPerformanceOptimizer.Models;

namespace SmartDataPerformanceOptimizer.Services;

public static class DatasetFactory
{
    private static readonly string[] Categories =
        ["Books", "Electronics", "Home", "Sports", "Stationery", "Clothing",
         "Toys", "Garden", "Beauty", "Food", "Automotive", "Music"];

    public static List<SaleRecord> Create(int count)
    {
        var random = new Random(20261212); // fixed seed makes runs reproducible
        var records = new List<SaleRecord>(count);
        for (int i = 0; i < count; i++)
        {
            records.Add(new SaleRecord(
                i + 1,
                random.Next(100, 900),
                Categories[random.Next(Categories.Length)],
                Math.Round((decimal)random.NextDouble() * 500 + 5, 2),
                DateTime.UtcNow.Date.AddDays(-random.Next(0, 365))));
        }
        return records;
    }
}
