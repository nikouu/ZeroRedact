```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                    | creditCardNumber    | Mean     | Error     | StdDev    | Median   | Allocated |
|-------------------------- |-------------------- |---------:|----------:|----------:|---------:|----------:|
| ValidateCreditCardNumbers | 3000 0000 0000 04   | 6.986 ns | 0.1548 ns | 0.2752 ns | 7.003 ns |         - |
| ValidateCreditCardNumbers | 3400 0000 0000 009  | 7.044 ns | 0.1527 ns | 0.2714 ns | 7.159 ns |         - |
| ValidateCreditCardNumbers | 4111 1111 1111 1111 | 8.085 ns | 0.1743 ns | 0.2500 ns | 8.225 ns |         - |
| ValidateCreditCardNumbers | 4111111111111111    | 3.852 ns | 0.0107 ns | 0.0100 ns | 3.851 ns |         - |
| ValidateCreditCardNumbers | 5500-0000-0000-0004 | 7.168 ns | 0.0293 ns | 0.0244 ns | 7.173 ns |         - |
