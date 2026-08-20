```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                | ipAddress   | Mean     | Error     | StdDev    | Median   | Allocated |
|---------------------- |------------ |---------:|----------:|----------:|---------:|----------:|
| ValidateIPv4Addresses | 10.0.0.1    | 1.116 ns | 0.0032 ns | 0.0027 ns | 1.117 ns |         - |
| ValidateIPv4Addresses | 192.168.1.1 | 1.205 ns | 0.0054 ns | 0.0051 ns | 1.205 ns |         - |
| ValidateIPv4Addresses | 8.8.8.8     | 4.337 ns | 0.1002 ns | 0.1979 ns | 4.432 ns |         - |
