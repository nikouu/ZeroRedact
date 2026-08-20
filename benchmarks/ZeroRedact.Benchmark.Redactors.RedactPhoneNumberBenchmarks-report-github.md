```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                         | PhoneNumberInput | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|------------------------------- |----------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactPhoneNumber_String       | 12:All           | 12.301 ns | 0.2761 ns | 0.4048 ns | 12.041 ns | 0.0031 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:All           | 13.815 ns | 0.0467 ns | 0.0390 ns | 13.810 ns | 0.0031 |      48 B |
| RedactPhoneNumber_String       | 12:FixedLength   |  8.799 ns | 0.0192 ns | 0.0150 ns |  8.801 ns |      - |         - |
| RedactPhoneNumber_ReadOnlySpan | 12:FixedLength   | 10.525 ns | 0.0294 ns | 0.0275 ns | 10.523 ns |      - |         - |
| RedactPhoneNumber_String       | 12:Full          | 13.912 ns | 0.0683 ns | 0.0639 ns | 13.890 ns | 0.0030 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:Full          | 15.378 ns | 0.0611 ns | 0.0510 ns | 15.371 ns | 0.0030 |      48 B |
| RedactPhoneNumber_String       | 12:ShowLastFour  | 14.278 ns | 0.0512 ns | 0.0479 ns | 14.268 ns | 0.0030 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:ShowLastFour  | 15.389 ns | 0.0878 ns | 0.0779 ns | 15.392 ns | 0.0030 |      48 B |
| RedactPhoneNumber_String       | 17:All           | 12.771 ns | 0.0469 ns | 0.0366 ns | 12.763 ns | 0.0036 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:All           | 13.902 ns | 0.2858 ns | 0.4189 ns | 13.648 ns | 0.0036 |      56 B |
| RedactPhoneNumber_String       | 17:FixedLength   |  9.333 ns | 0.0225 ns | 0.0210 ns |  9.332 ns |      - |         - |
| RedactPhoneNumber_ReadOnlySpan | 17:FixedLength   | 10.327 ns | 0.0341 ns | 0.0319 ns | 10.323 ns |      - |         - |
| RedactPhoneNumber_String       | 17:Full          | 18.637 ns | 0.3973 ns | 0.4575 ns | 18.820 ns | 0.0035 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:Full          | 20.491 ns | 0.3964 ns | 0.3893 ns | 20.616 ns | 0.0035 |      56 B |
| RedactPhoneNumber_String       | 17:ShowLastFour  | 15.929 ns | 0.0431 ns | 0.0382 ns | 15.935 ns | 0.0035 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:ShowLastFour  | 17.354 ns | 0.3621 ns | 0.5848 ns | 17.383 ns | 0.0035 |      56 B |
