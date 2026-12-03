```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                        | MACAddressInput      | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactMACAddress_String       | 00:1A(...)E:All [21] | 15.73 ns | 0.077 ns | 0.060 ns | 15.71 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)E:All [21] | 15.88 ns | 0.333 ns | 0.574 ns | 15.53 ns | 0.0035 |      56 B |
| RedactMACAddress_String       | 00:1A(...)ength [29] | 12.35 ns | 0.273 ns | 0.433 ns | 12.08 ns |      - |         - |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)ength [29] | 13.10 ns | 0.272 ns | 0.399 ns | 12.81 ns |      - |         - |
| RedactMACAddress_String       | 00:1A(...):Full [22] | 23.07 ns | 0.489 ns | 0.776 ns | 22.56 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...):Full [22] | 23.24 ns | 0.475 ns | 0.767 ns | 22.77 ns | 0.0035 |      56 B |
| RedactMACAddress_String       | 00:1A(...)tByte [30] | 23.61 ns | 0.496 ns | 0.843 ns | 22.98 ns | 0.0035 |      56 B |
| RedactMACAddress_ReadOnlySpan | 00:1A(...)tByte [30] | 23.98 ns | 0.110 ns | 0.122 ns | 23.96 ns | 0.0035 |      56 B |
