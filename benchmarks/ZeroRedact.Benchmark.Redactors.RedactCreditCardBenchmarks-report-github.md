```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                        | CreditCardInput      | Mean     | Error    | StdDev   | Median   | Gen0   | Allocated |
|------------------------------ |--------------------- |---------:|---------:|---------:|---------:|-------:|----------:|
| RedactCreditCard_String       | 16:All               | 13.22 ns | 0.042 ns | 0.035 ns | 13.22 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:All               | 13.65 ns | 0.021 ns | 0.021 ns | 13.65 ns | 0.0036 |      56 B |
| RedactCreditCard_String       | 16:FixedLength       | 10.47 ns | 0.045 ns | 0.035 ns | 10.48 ns |      - |         - |
| RedactCreditCard_ReadOnlySpan | 16:FixedLength       | 11.40 ns | 0.015 ns | 0.013 ns | 11.41 ns |      - |         - |
| RedactCreditCard_String       | 16:Full              | 18.38 ns | 0.021 ns | 0.017 ns | 18.37 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:Full              | 19.70 ns | 0.071 ns | 0.063 ns | 19.67 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 16:Sh(...)tFour [23] | 19.64 ns | 0.421 ns | 0.769 ns | 20.21 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:Sh(...)tFour [23] | 20.28 ns | 0.421 ns | 0.791 ns | 19.67 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 16:ShowLastFour      | 16.11 ns | 0.351 ns | 0.625 ns | 15.70 ns | 0.0035 |      56 B |
| RedactCreditCard_ReadOnlySpan | 16:ShowLastFour      | 16.51 ns | 0.105 ns | 0.088 ns | 16.52 ns | 0.0035 |      56 B |
| RedactCreditCard_String       | 19:All               | 14.22 ns | 0.207 ns | 0.194 ns | 14.23 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:All               | 14.85 ns | 0.310 ns | 0.535 ns | 14.57 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:FixedLength       | 11.43 ns | 0.245 ns | 0.455 ns | 11.38 ns |      - |         - |
| RedactCreditCard_ReadOnlySpan | 19:FixedLength       | 11.60 ns | 0.245 ns | 0.471 ns | 11.47 ns |      - |         - |
| RedactCreditCard_String       | 19:Full              | 22.07 ns | 0.462 ns | 0.771 ns | 21.75 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:Full              | 21.53 ns | 0.440 ns | 0.722 ns | 21.04 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:Sh(...)tFour [23] | 22.34 ns | 0.474 ns | 0.968 ns | 21.86 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:Sh(...)tFour [23] | 22.12 ns | 0.458 ns | 0.956 ns | 21.74 ns | 0.0041 |      64 B |
| RedactCreditCard_String       | 19:ShowLastFour      | 20.40 ns | 0.437 ns | 0.873 ns | 20.37 ns | 0.0041 |      64 B |
| RedactCreditCard_ReadOnlySpan | 19:ShowLastFour      | 22.10 ns | 0.456 ns | 0.845 ns | 21.82 ns | 0.0041 |      64 B |
