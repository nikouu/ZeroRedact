```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                | ipAddress            | Mean     | Error     | StdDev    | Median   | Allocated |
|---------------------- |--------------------- |---------:|----------:|----------:|---------:|----------:|
| ValidateIPv6Addresses | ::1                  | 2.053 ns | 0.0079 ns | 0.0070 ns | 2.053 ns |         - |
| ValidateIPv6Addresses | 2001:(...):7334 [39] | 1.781 ns | 0.0076 ns | 0.0071 ns | 1.779 ns |         - |
| ValidateIPv6Addresses | 2001:db8::2:1        | 1.206 ns | 0.0084 ns | 0.0070 ns | 1.208 ns |         - |
| ValidateIPv6Addresses | fe80:(...):890a [24] | 1.335 ns | 0.0416 ns | 0.0570 ns | 1.295 ns |         - |
