namespace SmartDataPerformanceOptimizer.Models;

public sealed record SaleRecord(
    int TransactionId,
    int ProductId,
    string Category,
    decimal Amount,
    DateTime TransactionDate);
