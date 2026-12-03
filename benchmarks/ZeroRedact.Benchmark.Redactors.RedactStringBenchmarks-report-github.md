```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                    | StringInput         | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|-------------------------- |-------------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactString_String       | 26:All              |  5.117 ns | 0.1318 ns | 0.2602 ns |  4.928 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:All              |  5.529 ns | 0.1247 ns | 0.2603 ns |  5.356 ns | 0.0051 |      80 B |
| RedactString_String       | 26:FirstHalf        |  7.422 ns | 0.1784 ns | 0.3351 ns |  7.206 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:FirstHalf        |  7.794 ns | 0.1695 ns | 0.3184 ns |  7.578 ns | 0.0051 |      80 B |
| RedactString_String       | 26:FixedLength      |  1.731 ns | 0.0635 ns | 0.1008 ns |  1.654 ns |      - |         - |
| RedactString_ReadOnlySpan | 26:FixedLength      |  1.726 ns | 0.0083 ns | 0.0069 ns |  1.725 ns |      - |         - |
| RedactString_String       | 26:IgnoreSymbols    | 13.507 ns | 0.2974 ns | 0.4968 ns | 13.188 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:IgnoreSymbols    | 13.854 ns | 0.2923 ns | 0.5041 ns | 13.494 ns | 0.0051 |      80 B |
| RedactString_String       | 26:SecondHalf       |  7.576 ns | 0.0553 ns | 0.0462 ns |  7.572 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:SecondHalf       |  8.038 ns | 0.0266 ns | 0.0222 ns |  8.039 ns | 0.0051 |      80 B |
| RedactString_String       | 26:ShowFirstAndLast |  5.878 ns | 0.1468 ns | 0.2863 ns |  5.658 ns | 0.0051 |      80 B |
| RedactString_ReadOnlySpan | 26:ShowFirstAndLast |  6.529 ns | 0.1437 ns | 0.2769 ns |  6.343 ns | 0.0051 |      80 B |
| RedactString_String       | 5:All               |  3.806 ns | 0.1050 ns | 0.1755 ns |  3.674 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:All               |  4.230 ns | 0.0239 ns | 0.0200 ns |  4.236 ns | 0.0020 |      32 B |
| RedactString_String       | 5:FirstHalf         |  5.383 ns | 0.1362 ns | 0.2121 ns |  5.533 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:FirstHalf         |  5.569 ns | 0.0257 ns | 0.0200 ns |  5.567 ns | 0.0020 |      32 B |
| RedactString_String       | 5:FixedLength       |  1.748 ns | 0.0638 ns | 0.1011 ns |  1.670 ns |      - |         - |
| RedactString_ReadOnlySpan | 5:FixedLength       |  1.766 ns | 0.0491 ns | 0.0705 ns |  1.721 ns |      - |         - |
| RedactString_String       | 5:IgnoreSymbols     |  5.006 ns | 0.1298 ns | 0.2058 ns |  4.872 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:IgnoreSymbols     |  5.598 ns | 0.1261 ns | 0.2106 ns |  5.440 ns | 0.0020 |      32 B |
| RedactString_String       | 5:SecondHalf        |  5.426 ns | 0.1364 ns | 0.2123 ns |  5.281 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:SecondHalf        |  5.866 ns | 0.1319 ns | 0.2168 ns |  5.716 ns | 0.0020 |      32 B |
| RedactString_String       | 5:ShowFirstAndLast  |  4.102 ns | 0.0165 ns | 0.0146 ns |  4.101 ns | 0.0020 |      32 B |
| RedactString_ReadOnlySpan | 5:ShowFirstAndLast  |  4.981 ns | 0.0223 ns | 0.0174 ns |  4.975 ns | 0.0020 |      32 B |
| RedactString_String       | 8:All               |  4.023 ns | 0.0320 ns | 0.0250 ns |  4.013 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:All               |  4.836 ns | 0.1095 ns | 0.1769 ns |  4.725 ns | 0.0025 |      40 B |
| RedactString_String       | 8:FirstHalf         |  5.393 ns | 0.0231 ns | 0.0283 ns |  5.392 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:FirstHalf         |  6.005 ns | 0.1328 ns | 0.2144 ns |  5.883 ns | 0.0025 |      40 B |
| RedactString_String       | 8:FixedLength       |  1.643 ns | 0.0627 ns | 0.0957 ns |  1.578 ns |      - |         - |
| RedactString_ReadOnlySpan | 8:FixedLength       |  1.723 ns | 0.0075 ns | 0.0059 ns |  1.724 ns |      - |         - |
| RedactString_String       | 8:IgnoreSymbols     |  5.783 ns | 0.0317 ns | 0.0248 ns |  5.774 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:IgnoreSymbols     |  6.564 ns | 0.1454 ns | 0.2349 ns |  6.386 ns | 0.0025 |      40 B |
| RedactString_String       | 8:SecondHalf        |  5.576 ns | 0.1010 ns | 0.0843 ns |  5.537 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:SecondHalf        |  6.319 ns | 0.1387 ns | 0.2355 ns |  6.165 ns | 0.0025 |      40 B |
| RedactString_String       | 8:ShowFirstAndLast  |  4.513 ns | 0.0179 ns | 0.0140 ns |  4.516 ns | 0.0025 |      40 B |
| RedactString_ReadOnlySpan | 8:ShowFirstAndLast  |  5.092 ns | 0.0748 ns | 0.0584 ns |  5.064 ns | 0.0025 |      40 B |
