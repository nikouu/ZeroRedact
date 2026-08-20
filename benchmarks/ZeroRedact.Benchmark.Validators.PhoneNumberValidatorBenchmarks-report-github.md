```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method              | phoneNumber       | Mean     | Error     | StdDev    | Allocated |
|-------------------- |------------------ |---------:|----------:|----------:|----------:|
| ValidatePhoneNumber | +1 (555) 123-4567 | 4.129 ns | 0.0240 ns | 0.0213 ns |         - |
| ValidatePhoneNumber | +15551234567      | 3.622 ns | 0.0878 ns | 0.1754 ns |         - |
| ValidatePhoneNumber | +81-90-1234-5678  | 3.665 ns | 0.0140 ns | 0.0124 ns |         - |
| ValidatePhoneNumber | 15551234567       | 3.310 ns | 0.0507 ns | 0.0474 ns |         - |
