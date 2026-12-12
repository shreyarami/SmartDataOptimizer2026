# Performance Profiling Notes

## Profiling objective
Locate the repeated dataset scans in `BaselineAnalyzer.CalculateTotals` and compare them with the optimized single-pass dictionary aggregation in `OptimizedAnalyzer.CalculateTotals`.

## Reproducible benchmark procedure
1. Build and run with `dotnet run -c Release`.
2. The program performs a correctness check before timing.
3. It warms up each path, then records five repetitions.
4. `Stopwatch` records elapsed time; `GC.GetTotalAllocatedBytes` records allocated bytes during each measured action.
5. The application writes `BenchmarkResults.csv` beside the built application under `Reports`.

## Visual Studio Diagnostic Tools procedure
Open the project in Visual Studio, select Release, then use Debug > Performance Profiler. Capture CPU Usage and .NET Object Allocation where available. Save the profiler output separately and summarize the observed hot path and allocation behavior below.

## Results
Use the generated `BenchmarkResults.csv` from the machine used for submission. Do not substitute fabricated measurements.

| Scenario | Average time (ms) | Average allocated bytes |
|---|---:|---:|
| Baseline | See generated CSV | See generated CSV |
| Optimized (first pass) | See generated CSV | See generated CSV |
| Optimized (cached) | See generated CSV | See generated CSV |

## Expected code-level findings (not measured claims)
- Baseline scans all records once for each category: O(C × N).
- Optimized implementation aggregates all records in one pass using a dictionary: average O(N).
- Cached path reuses a previous result for the same unchanged list snapshot.
- Dictionary aggregation uses additional memory for category totals, but avoids repeated scans.

## Limitations
Benchmark results vary by hardware and runtime. The built-in allocation counter measures managed bytes allocated during the measured action; it is not a complete measure of process working-set memory. Visual Studio profiling is a separate optional diagnostic step and must be run locally to produce an authentic profiler capture.
