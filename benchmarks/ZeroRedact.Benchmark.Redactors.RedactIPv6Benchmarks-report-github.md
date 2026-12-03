```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                  | IPv6Input            | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactIPv6_String       | 2001:(...)4:All [43] | 33.17 ns | 0.674 ns | 0.967 ns | 32.66 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...)4:All [43] | 33.58 ns | 0.245 ns | 0.192 ns | 33.53 ns | 0.0066 |     104 B |
| RedactIPv6_String       | 2001:(...)ength [51] | 26.88 ns | 0.566 ns | 0.811 ns | 26.38 ns |      - |         - |
| RedactIPv6_ReadOnlySpan | 2001:(...)ength [51] | 28.61 ns | 0.578 ns | 0.900 ns | 28.00 ns |      - |         - |
| RedactIPv6_String       | 2001:(...):Full [44] | 46.06 ns | 0.197 ns | 0.154 ns | 46.03 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...):Full [44] | 46.18 ns | 0.942 ns | 1.573 ns | 45.12 ns | 0.0066 |     104 B |
| RedactIPv6_String       | 2001:(...)artet [55] | 50.91 ns | 0.324 ns | 0.271 ns | 50.85 ns | 0.0066 |     104 B |
| RedactIPv6_ReadOnlySpan | 2001:(...)artet [55] | 53.52 ns | 1.081 ns | 1.746 ns | 52.25 ns | 0.0066 |     104 B |
