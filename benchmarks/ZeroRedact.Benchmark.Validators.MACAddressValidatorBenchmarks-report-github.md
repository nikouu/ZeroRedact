```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method               | macAddress           | Mean     | Error     | StdDev    | Median   | Allocated |
|--------------------- |--------------------- |---------:|----------:|----------:|---------:|----------:|
| ValidateMacAddresses | 00-1A-2B-3C-4D-5E    | 6.310 ns | 0.1404 ns | 0.4074 ns | 6.188 ns |         - |
| ValidateMacAddresses | 00-1A(...)6F-70 [23] | 8.399 ns | 0.1703 ns | 0.2651 ns | 8.338 ns |         - |
| ValidateMacAddresses | 00:1A:2B:3C:4D:5E    | 6.530 ns | 0.1457 ns | 0.3939 ns | 6.555 ns |         - |
| ValidateMacAddresses | 00:1A(...)6F:70 [23] | 9.021 ns | 0.1916 ns | 0.3405 ns | 8.774 ns |         - |
