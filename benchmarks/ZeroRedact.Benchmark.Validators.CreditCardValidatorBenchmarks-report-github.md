```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                    | creditCardNumber    | Mean     | Error     | StdDev    | Median   | Allocated |
|-------------------------- |-------------------- |---------:|----------:|----------:|---------:|----------:|
| ValidateCreditCardNumbers | 3000 0000 0000 04   | 6.584 ns | 0.0146 ns | 0.0122 ns | 6.584 ns |         - |
| ValidateCreditCardNumbers | 3400 0000 0000 009  | 7.333 ns | 0.1587 ns | 0.2376 ns | 7.197 ns |         - |
| ValidateCreditCardNumbers | 4111 1111 1111 1111 | 7.987 ns | 0.1722 ns | 0.2630 ns | 7.791 ns |         - |
| ValidateCreditCardNumbers | 4111111111111111    | 3.654 ns | 0.0125 ns | 0.0098 ns | 3.654 ns |         - |
| ValidateCreditCardNumbers | 5500-0000-0000-0004 | 7.770 ns | 0.1398 ns | 0.1092 ns | 7.768 ns |         - |
