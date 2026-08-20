```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                        | MACAddressInput      | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactMACAddress_String       | 00:1A(...)E:All [21] | 13.28 ns | 0.294 ns | 0.457 ns | 12.96 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)E:All [21] | 15.19 ns | 0.064 ns | 0.060 ns | 15.19 ns | 0.0035 |      56 B |
| RedactMACAddress_String       | 00:1A(...)ength [29] | 10.71 ns | 0.191 ns | 0.255 ns | 10.61 ns |      - |         - |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)ength [29] | 10.65 ns | 0.037 ns | 0.035 ns | 10.65 ns |      - |         - |
| RedactMACAddress_String       | 00:1A(...):Full [22] | 16.21 ns | 0.054 ns | 0.048 ns | 16.22 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...):Full [22] | 17.92 ns | 0.351 ns | 0.344 ns | 18.04 ns | 0.0035 |      56 B |
| RedactMACAddress_String       | 00:1A(...)tByte [30] | 18.77 ns | 0.043 ns | 0.038 ns | 18.77 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)tByte [30] | 21.09 ns | 0.081 ns | 0.075 ns | 21.11 ns | 0.0035 |      56 B |
