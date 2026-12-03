```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                | ipAddress            | Mean      | Error     | StdDev    | Allocated |
|---------------------- |--------------------- |----------:|----------:|----------:|----------:|
| ValidateIPv6Addresses | ::1                  |  5.730 ns | 0.1286 ns | 0.2626 ns |         - |
| ValidateIPv6Addresses | 2001:(...):7334 [39] | 22.672 ns | 0.3788 ns | 0.5433 ns |         - |
| ValidateIPv6Addresses | 2001:db8::2:1        |  7.634 ns | 0.0473 ns | 0.0581 ns |         - |
| ValidateIPv6Addresses | fe80:(...):890a [24] | 11.600 ns | 0.0997 ns | 0.0779 ns |         - |
