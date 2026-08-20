```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                 | value                | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|----------------------- |--------------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactFirstHalfString0 | abcde(...)vwxyz [26] |  6.961 ns | 0.0315 ns | 0.0295 ns |  6.948 ns | 0.0051 |      80 B |
| RedactFirstHalfString1 | abcde(...)vwxyz [26] | 12.356 ns | 0.2725 ns | 0.4400 ns | 12.089 ns | 0.0112 |     176 B |
| RedactFirstHalfString2 | abcde(...)vwxyz [26] | 11.937 ns | 0.0258 ns | 0.0216 ns | 11.943 ns | 0.0112 |     176 B |
| RedactFirstHalfString3 | abcde(...)vwxyz [26] | 16.393 ns | 0.1313 ns | 0.1228 ns | 16.407 ns | 0.0133 |     208 B |
| RedactFirstHalfString4 | abcde(...)vwxyz [26] | 25.850 ns | 0.4625 ns | 0.4326 ns | 25.932 ns | 0.0173 |     272 B |
| RedactFirstHalfString5 | abcde(...)vwxyz [26] | 63.404 ns | 1.2668 ns | 1.4081 ns | 62.787 ns | 0.0106 |     168 B |
| RedactFirstHalfString6 | abcde(...)vwxyz [26] | 10.003 ns | 0.0413 ns | 0.0323 ns |  9.992 ns | 0.0082 |     128 B |
