```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                    | StringInput         | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|-------------------------- |-------------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactString_String       | 26:All              |  4.900 ns | 0.0107 ns | 0.0083 ns |  4.900 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:All              |  5.765 ns | 0.0232 ns | 0.0206 ns |  5.770 ns | 0.0051 |      80 B |
| RedactString_String       | 26:FirstHalf        |  7.737 ns | 0.0306 ns | 0.0286 ns |  7.735 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:FirstHalf        |  8.287 ns | 0.1673 ns | 0.1565 ns |  8.317 ns | 0.0051 |      80 B |
| RedactString_String       | 26:FixedLength      |  1.791 ns | 0.0651 ns | 0.0750 ns |  1.833 ns |      - |         - |
| RedactString_ReadOnlySpan | 26:FixedLength      |  1.810 ns | 0.0076 ns | 0.0067 ns |  1.810 ns |      - |         - |
| RedactString_String       | 26:IgnoreSymbols    | 13.846 ns | 0.2994 ns | 0.4748 ns | 13.563 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:IgnoreSymbols    | 14.748 ns | 0.2484 ns | 0.2324 ns | 14.814 ns | 0.0051 |      80 B |
| RedactString_String       | 26:SecondHalf       |  7.594 ns | 0.0292 ns | 0.0259 ns |  7.601 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:SecondHalf       |  8.172 ns | 0.0183 ns | 0.0162 ns |  8.175 ns | 0.0051 |      80 B |
| RedactString_String       | 26:ShowFirstAndLast |  6.015 ns | 0.1459 ns | 0.1845 ns |  6.079 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:ShowFirstAndLast |  6.867 ns | 0.0149 ns | 0.0124 ns |  6.865 ns | 0.0051 |      80 B |
| RedactString_String       | 5:All               |  3.951 ns | 0.1077 ns | 0.1153 ns |  3.996 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:All               |  4.530 ns | 0.0328 ns | 0.0306 ns |  4.524 ns | 0.0020 |      32 B |
| RedactString_String       | 5:FirstHalf         |  5.118 ns | 0.0168 ns | 0.0149 ns |  5.122 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:FirstHalf         |  5.835 ns | 0.1293 ns | 0.2051 ns |  5.682 ns | 0.0020 |      32 B |
| RedactString_String       | 5:FixedLength       |  1.480 ns | 0.0094 ns | 0.0078 ns |  1.480 ns |      - |         - |
| RedactString_ReadOnlySpan | 5:FixedLength       |  1.818 ns | 0.0331 ns | 0.0310 ns |  1.824 ns |      - |         - |
| RedactString_String       | 5:IgnoreSymbols     |  5.044 ns | 0.0359 ns | 0.0281 ns |  5.043 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:IgnoreSymbols     |  5.632 ns | 0.1287 ns | 0.1845 ns |  5.751 ns | 0.0020 |      32 B |
| RedactString_String       | 5:SecondHalf        |  5.636 ns | 0.0346 ns | 0.0324 ns |  5.642 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:SecondHalf        |  5.724 ns | 0.0234 ns | 0.0196 ns |  5.725 ns | 0.0020 |      32 B |
| RedactString_String       | 5:ShowFirstAndLast  |  4.547 ns | 0.0270 ns | 0.0253 ns |  4.546 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:ShowFirstAndLast  |  5.028 ns | 0.0379 ns | 0.0296 ns |  5.019 ns | 0.0020 |      32 B |
| RedactString_String       | 8:All               |  3.958 ns | 0.0140 ns | 0.0124 ns |  3.957 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:All               |  4.638 ns | 0.0147 ns | 0.0138 ns |  4.638 ns | 0.0025 |      40 B |
| RedactString_String       | 8:FirstHalf         |  5.578 ns | 0.1395 ns | 0.2000 ns |  5.472 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:FirstHalf         |  6.288 ns | 0.1371 ns | 0.2094 ns |  6.385 ns | 0.0025 |      40 B |
| RedactString_String       | 8:FixedLength       |  1.479 ns | 0.0047 ns | 0.0044 ns |  1.479 ns |      - |         - |
| RedactString_ReadOnlySpan | 8:FixedLength       |  1.806 ns | 0.0509 ns | 0.0586 ns |  1.835 ns |      - |         - |
| RedactString_String       | 8:IgnoreSymbols     |  6.419 ns | 0.1562 ns | 0.1976 ns |  6.515 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:IgnoreSymbols     |  6.379 ns | 0.0228 ns | 0.0202 ns |  6.375 ns | 0.0025 |      40 B |
| RedactString_String       | 8:SecondHalf        |  6.107 ns | 0.0243 ns | 0.0227 ns |  6.097 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:SecondHalf        |  6.494 ns | 0.1440 ns | 0.1658 ns |  6.556 ns | 0.0025 |      40 B |
| RedactString_String       | 8:ShowFirstAndLast  |  4.828 ns | 0.0215 ns | 0.0180 ns |  4.835 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:ShowFirstAndLast  |  5.857 ns | 0.0293 ns | 0.0274 ns |  5.856 ns | 0.0025 |      40 B |
