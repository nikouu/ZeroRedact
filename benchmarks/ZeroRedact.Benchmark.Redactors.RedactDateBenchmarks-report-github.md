```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method              | DateInput    | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|-------------------- |------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactDate_DateTime | All          | 30.855 ns | 0.1322 ns | 0.1172 ns | 30.898 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | All          | 31.608 ns | 0.1708 ns | 0.1426 ns | 31.578 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Day          | 64.941 ns | 0.1538 ns | 0.1284 ns | 64.950 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Day          | 69.334 ns | 0.2867 ns | 0.2682 ns | 69.384 ns | 0.0025 |      40 B |
| RedactDate_DateTime | DayAndMonth  | 74.030 ns | 1.4881 ns | 2.2274 ns | 72.434 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | DayAndMonth  | 76.773 ns | 0.8780 ns | 0.6855 ns | 77.034 ns | 0.0025 |      40 B |
| RedactDate_DateTime | DayAndYear   | 78.018 ns | 1.5694 ns | 2.3004 ns | 76.414 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | DayAndYear   | 75.694 ns | 0.2688 ns | 0.2245 ns | 75.761 ns | 0.0025 |      40 B |
| RedactDate_DateTime | FixedLength  |  8.050 ns | 0.1079 ns | 0.0842 ns |  8.031 ns |      - |         - |
| RedactDate_DateOnly | FixedLength  |  8.031 ns | 0.0336 ns | 0.0281 ns |  8.028 ns |      - |         - |
| RedactDate_DateTime | Full         | 35.403 ns | 0.7360 ns | 1.0317 ns | 35.959 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Full         | 33.145 ns | 0.2976 ns | 0.2638 ns | 33.107 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Month        | 68.717 ns | 0.1337 ns | 0.1116 ns | 68.706 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Month        | 69.145 ns | 1.3882 ns | 2.0348 ns | 67.904 ns | 0.0025 |      40 B |
| RedactDate_DateTime | MonthAndYear | 82.229 ns | 1.2519 ns | 1.1711 ns | 82.555 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | MonthAndYear | 79.244 ns | 1.5927 ns | 2.1802 ns | 78.079 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Year         | 76.936 ns | 0.2387 ns | 0.2233 ns | 76.952 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Year         | 70.821 ns | 0.2077 ns | 0.1735 ns | 70.860 ns | 0.0025 |      40 B |
