```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                         | PhoneNumberInput | Mean      | Error     | StdDev    | Median    | Gen0   | Allocated |
|------------------------------- |----------------- |----------:|----------:|----------:|----------:|-------:|----------:|
| RedactPhoneNumber_String       | 12:All           | 11.851 ns | 0.1295 ns | 0.1011 ns | 11.828 ns | 0.0031 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:All           | 13.239 ns | 0.2796 ns | 0.4516 ns | 12.909 ns | 0.0031 |      48 B |
| RedactPhoneNumber_String       | 12:FixedLength   |  8.938 ns | 0.1779 ns | 0.1664 ns |  8.919 ns |      - |         - |
| RedactPhoneNumber_ReadOnlySpan | 12:FixedLength   |  9.877 ns | 0.2084 ns | 0.3119 ns |  9.668 ns |      - |         - |
| RedactPhoneNumber_String       | 12:Full          | 15.701 ns | 0.3350 ns | 0.5778 ns | 15.359 ns | 0.0030 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:Full          | 14.755 ns | 0.0913 ns | 0.0762 ns | 14.769 ns | 0.0030 |      48 B |
| RedactPhoneNumber_String       | 12:ShowLastFour  | 16.855 ns | 0.3669 ns | 0.6130 ns | 16.446 ns | 0.0030 |      48 B |
| RedactPhoneNumber_ReadOnlySpan | 12:ShowLastFour  | 16.434 ns | 0.3381 ns | 0.5742 ns | 16.081 ns | 0.0030 |      48 B |
| RedactPhoneNumber_String       | 17:All           | 14.029 ns | 0.3063 ns | 0.6188 ns | 13.993 ns | 0.0035 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:All           | 14.061 ns | 0.2934 ns | 0.5365 ns | 13.753 ns | 0.0036 |      56 B |
| RedactPhoneNumber_String       | 17:FixedLength   | 12.159 ns | 0.2717 ns | 0.6867 ns | 12.349 ns |      - |         - |
| RedactPhoneNumber_ReadOnlySpan | 17:FixedLength   | 11.057 ns | 0.2353 ns | 0.3664 ns | 10.810 ns |      - |         - |
| RedactPhoneNumber_String       | 17:Full          | 18.719 ns | 0.0866 ns | 0.0723 ns | 18.688 ns | 0.0035 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:Full          | 19.966 ns | 0.4130 ns | 0.6901 ns | 19.405 ns | 0.0035 |      56 B |
| RedactPhoneNumber_String       | 17:ShowLastFour  | 18.348 ns | 0.3965 ns | 0.6944 ns | 17.882 ns | 0.0035 |      56 B |
| RedactPhoneNumber_ReadOnlySpan | 17:ShowLastFour  | 18.345 ns | 0.3807 ns | 0.6465 ns | 18.085 ns | 0.0035 |      56 B |
