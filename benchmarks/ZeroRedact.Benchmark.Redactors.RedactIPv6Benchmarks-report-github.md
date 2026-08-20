```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                  | IPv6Input            | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|------------------------ |--------------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactIPv6_String       | 2001:(...)4:All [43] | 16.659 ns | 0.0576 ns | 0.0538 ns | 16.654 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...)4:All [43] | 17.385 ns | 0.3587 ns | 0.5369 ns | 17.730 ns | 0.0066 |     104 B |
| RedactIPv6_String       | 2001:(...)ength [51] |  9.915 ns | 0.2250 ns | 0.3154 ns |  9.692 ns |      - |         - |
| RedactIPv6_ReadOnlySpan | 2001:(...)ength [51] | 11.338 ns | 0.2314 ns | 0.2273 ns | 11.410 ns |      - |         - |
| RedactIPv6_String       | 2001:(...):Full [44] | 28.657 ns | 0.0934 ns | 0.0828 ns | 28.659 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...):Full [44] | 30.279 ns | 0.0641 ns | 0.0599 ns | 30.289 ns | 0.0066 |     104 B |
| RedactIPv6_String       | 2001:(...)artet [55] | 29.583 ns | 0.6238 ns | 0.7184 ns | 29.858 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...)artet [55] | 30.573 ns | 0.0817 ns | 0.0724 ns | 30.579 ns | 0.0066 |     104 B |
