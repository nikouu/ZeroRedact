```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                  | IPv4Input            | Mean      | Error     | StdDev    | Gen0   | Allocated |
|------------------------ |--------------------- |----------:|----------:|----------:|-------:|----------:|
| RedactIPv4_String       | 192.168.0.1:All      | 12.656 ns | 0.1465 ns | 0.1799 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.168.0.1:All      | 13.841 ns | 0.0372 ns | 0.0348 ns | 0.0031 |      48 B |
| RedactIPv4_String       | 192.1(...)ength [23] |  9.446 ns | 0.0447 ns | 0.0373 ns |      - |         - |
| RedactIPv4_ReadOnlySpan | 192.1(...)ength [23] | 11.019 ns | 0.2341 ns | 0.2786 ns |      - |         - |
| RedactIPv4_String       | 192.168.0.1:Full     | 13.892 ns | 0.0505 ns | 0.0422 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.168.0.1:Full     | 14.625 ns | 0.0304 ns | 0.0269 ns | 0.0030 |      48 B |
| RedactIPv4_String       | 192.1(...)Octet [25] | 16.743 ns | 0.0375 ns | 0.0313 ns | 0.0030 |      48 B |
| RedactIPv4_ReadOnlySpan | 192.1(...)Octet [25] | 17.468 ns | 0.3645 ns | 0.4990 ns | 0.0030 |      48 B |
