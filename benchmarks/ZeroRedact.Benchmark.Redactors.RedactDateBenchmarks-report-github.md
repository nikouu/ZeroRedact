```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method              | DateInput    | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|-------------------- |------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactDate_DateTime | All          | 30.734 ns | 0.6491 ns | 1.4248 ns | 30.369 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | All          | 29.844 ns | 0.6200 ns | 0.7841 ns | 30.174 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Day          | 67.838 ns | 1.2353 ns | 1.8490 ns | 67.630 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Day          | 64.866 ns | 0.5749 ns | 0.4488 ns | 64.697 ns | 0.0025 |      40 B |
| RedactDate_DateTime | DayAndMonth  | 73.047 ns | 1.4742 ns | 2.3806 ns | 71.347 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | DayAndMonth  | 72.505 ns | 1.4432 ns | 2.1601 ns | 71.022 ns | 0.0025 |      40 B |
| RedactDate_DateTime | DayAndYear   | 77.008 ns | 1.5686 ns | 2.5329 ns | 75.160 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | DayAndYear   | 75.192 ns | 1.5330 ns | 2.2946 ns | 73.775 ns | 0.0025 |      40 B |
| RedactDate_DateTime | FixedLength  |  7.735 ns | 0.0141 ns | 0.0110 ns |  7.734 ns |      - |         - |
| RedactDate_DateOnly | FixedLength  |  7.739 ns | 0.0244 ns | 0.0204 ns |  7.735 ns |      - |         - |
| RedactDate_DateTime | Full         | 33.573 ns | 0.6932 ns | 1.0585 ns | 32.859 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Full         | 33.594 ns | 0.7012 ns | 1.1322 ns | 32.798 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Month        | 70.450 ns | 1.4123 ns | 2.2806 ns | 68.782 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Month        | 68.292 ns | 1.3767 ns | 2.1433 ns | 67.040 ns | 0.0025 |      40 B |
| RedactDate_DateTime | MonthAndYear | 77.619 ns | 0.1585 ns | 0.1556 ns | 77.623 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | MonthAndYear | 79.845 ns | 1.6035 ns | 2.5894 ns | 77.924 ns | 0.0025 |      40 B |
| RedactDate_DateTime | Year         | 73.573 ns | 1.4881 ns | 2.4451 ns | 71.670 ns | 0.0025 |      40 B |
| RedactDate_DateOnly | Year         | 73.703 ns | 1.5081 ns | 2.4353 ns | 71.838 ns | 0.0025 |      40 B |
