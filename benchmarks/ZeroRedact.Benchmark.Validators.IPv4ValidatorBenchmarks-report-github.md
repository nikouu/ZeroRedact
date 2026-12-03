```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                | ipAddress   | Mean     | Error     | StdDev    | Median   | Allocated |
|---------------------- |------------ |---------:|----------:|----------:|---------:|----------:|
| ValidateIPv4Addresses | 10.0.0.1    | 3.370 ns | 0.0786 ns | 0.1691 ns | 3.268 ns |         - |
| ValidateIPv4Addresses | 192.168.1.1 | 5.706 ns | 0.1277 ns | 0.2460 ns | 5.707 ns |         - |
| ValidateIPv4Addresses | 8.8.8.8     | 3.548 ns | 0.0841 ns | 0.1309 ns | 3.551 ns |         - |
