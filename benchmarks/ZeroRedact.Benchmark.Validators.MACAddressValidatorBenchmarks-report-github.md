```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method               | macAddress           | Mean     | Error     | StdDev    | Allocated |
|--------------------- |--------------------- |---------:|----------:|----------:|----------:|
| ValidateMacAddresses | 00-1A-2B-3C-4D-5E    | 1.101 ns | 0.0037 ns | 0.0033 ns |         - |
| ValidateMacAddresses | 00-1A(...)6F-70 [23] | 1.250 ns | 0.0040 ns | 0.0034 ns |         - |
| ValidateMacAddresses | 00:1A:2B:3C:4D:5E    | 1.108 ns | 0.0037 ns | 0.0031 ns |         - |
| ValidateMacAddresses | 00:1A(...)6F:70 [23] | 1.143 ns | 0.0031 ns | 0.0024 ns |         - |
