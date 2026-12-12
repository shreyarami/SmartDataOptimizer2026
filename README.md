# C# Smart Data Processing and Performance Optimization System

## Overview
This .NET 8 console application compares a deliberately inefficient sales-category aggregation algorithm with a single-pass dictionary-based implementation. It also demonstrates caching for repeated requests.

## Requirements
- .NET 8 SDK
- Windows, macOS, or Linux

## Run
Open a terminal in this folder and execute:

```bash
dotnet restore
dotnet run -c Release
```

The program runs a correctness self-test, creates a deterministic 100,000-record sample dataset, benchmarks baseline/optimized/cached paths, and writes measured results to `bin/Release/net8.0/Reports/BenchmarkResults.csv`.

## Project structure
- `Models/SaleRecord.cs` - sales record model.
- `Services/BaselineAnalyzer.cs` - baseline repeated-scan implementation.
- `Services/OptimizedAnalyzer.cs` - single-pass dictionary aggregation and cached result.
- `Services/DatasetFactory.cs` - reproducible sample data generator.
- `Tests/SelfTests.cs` - built-in correctness/equivalence test.
- `Reports/` - profiling guide and benchmark output location.

## Important measurement note
Timing and allocation results depend on the machine, .NET runtime, power mode, and background activity. Do not copy example numbers from another computer. Run the Release build and attach the generated CSV and (if available) a Visual Studio Diagnostic Tools screenshot/export to your submission.

## Visual Studio profiling
1. Open the `.csproj` in Visual Studio.
2. Select **Release** configuration.
3. Choose **Debug > Performance Profiler**.
4. Select **CPU Usage** and **.NET Object Allocation** (if available).
5. Start profiling and run the application.
6. Save/export the profiler report or capture the relevant summary.
7. Record the top hot paths and allocation observations in `Reports/ProfilingNotes.md`.

## Complexity
- Baseline: O(C × N), where C is the number of categories and N is the number of records.
- Optimized: average O(N) time and O(C) aggregation storage.
- Cached lookup: avoids re-aggregation for an unchanged input snapshot.

The cache is intended for an unchanged list snapshot. If records are edited, create a new list/snapshot or a new analyzer instance before recalculating.
