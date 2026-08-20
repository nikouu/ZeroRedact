```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                        | CreditCardInput      | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactCreditCard_String       | 16:All               | 12.84 ns | 0.285 ns | 0.461 ns | 12.51 ns | 0.0036 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:All               | 13.99 ns | 0.242 ns | 0.248 ns | 13.87 ns | 0.0036 |      56 B |
| RedactCreditCard_String       | 16:FixedLength       | 10.29 ns | 0.233 ns | 0.304 ns | 10.48 ns |      - |         - |
| RedactCreditCard_ReadOnlySpan | 16:FixedLength       | 10.68 ns | 0.078 ns | 0.065 ns | 10.66 ns |      - |         - |
| RedactCreditCard_String       | 16:Full              | 17.65 ns | 0.063 ns | 0.053 ns | 17.65 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:Full              | 18.65 ns | 0.094 ns | 0.084 ns | 18.65 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 16:Sh(...)tFour [23] | 19.51 ns | 0.089 ns | 0.083 ns | 19.52 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:Sh(...)tFour [23] | 19.04 ns | 0.038 ns | 0.034 ns | 19.05 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 16:ShowLastFour      | 16.42 ns | 0.083 ns | 0.077 ns | 16.44 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:ShowLastFour      | 15.87 ns | 0.052 ns | 0.044 ns | 15.86 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 19:All               | 15.05 ns | 0.197 ns | 0.184 ns | 15.07 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:All               | 14.06 ns | 0.056 ns | 0.044 ns | 14.07 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:FixedLength       | 10.91 ns | 0.036 ns | 0.030 ns | 10.91 ns |      - |         - |
| RedactCreditCard_ReadOnlySpan | 19:FixedLength       | 11.70 ns | 0.241 ns | 0.361 ns | 11.89 ns |      - |         - |
| RedactCreditCard_String       | 19:Full              | 20.65 ns | 0.336 ns | 0.315 ns | 20.71 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:Full              | 21.33 ns | 0.084 ns | 0.065 ns | 21.32 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:Sh(...)tFour [23] | 22.25 ns | 0.472 ns | 0.692 ns | 22.00 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:Sh(...)tFour [23] | 23.09 ns | 0.215 ns | 0.202 ns | 23.13 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:ShowLastFour      | 21.18 ns | 0.418 ns | 0.572 ns | 21.35 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:ShowLastFour      | 22.71 ns | 0.204 ns | 0.181 ns | 22.70 ns | 0.0041 |      64 B |
