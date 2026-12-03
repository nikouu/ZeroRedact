```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                  | IPv4Input            | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactIPv4_String       | 192.168.0.1:All      | 13.80 ns | 0.048 ns | 0.040 ns | 13.80 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.168.0.1:All      | 14.15 ns | 0.294 ns | 0.466 ns | 13.84 ns | 0.0030 |      48 B |
| RedactIPv4_String       | 192.1(...)ength [23] | 10.78 ns | 0.034 ns | 0.026 ns | 10.78 ns |      - |         - |
| RedactIPv4_ReadOnlySpan | 192.1(...)ength [23] | 11.91 ns | 0.030 ns | 0.025 ns | 11.90 ns |      - |         - |
| RedactIPv4_String       | 192.168.0.1:Full     | 15.27 ns | 0.122 ns | 0.095 ns | 15.26 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.168.0.1:Full     | 16.05 ns | 0.336 ns | 0.579 ns | 15.72 ns | 0.0030 |      48 B |
| RedactIPv4_String       | 192.1(...)Octet [25] | 17.43 ns | 0.377 ns | 0.671 ns | 16.94 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.1(...)Octet [25] | 17.52 ns | 0.365 ns | 0.620 ns | 17.08 ns | 0.0030 |      48 B |
