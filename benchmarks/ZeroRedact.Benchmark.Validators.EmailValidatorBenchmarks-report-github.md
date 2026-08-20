```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.8655/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.300-preview.0.26177.108
  [Host]     : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3


```
| Method                 | emailAddress         | Mean      | Error     | StdDev    | Median    | Allocated |
|----------------------- |--------------------- |----------:|----------:|----------:|----------:|----------:|
| ValidateEmailAddresses | _______@example.com  |  5.988 ns | 0.1306 ns | 0.1788 ns |  5.894 ns |         - |
| ValidateEmailAddresses | .email@example.com   |  6.343 ns | 0.1425 ns | 0.4201 ns |  6.364 ns |         - |
| ValidateEmailAddresses | @example.com         |  3.955 ns | 0.0406 ns | 0.0379 ns |  3.965 ns |         - |
| ValidateEmailAddresses | #@%^%#$@#$@#.com     |  6.418 ns | 0.1409 ns | 0.1730 ns |  6.393 ns |         - |
| ValidateEmailAddresses | email(...)e.com [24] |  2.693 ns | 0.0697 ns | 0.1292 ns |  2.754 ns |         - |
| ValidateEmailAddresses | email.@example.com   |  7.662 ns | 0.1684 ns | 0.2814 ns |  7.655 ns |         - |
| ValidateEmailAddresses | email@example        |  4.149 ns | 0.0050 ns | 0.0045 ns |  4.150 ns |         - |
| ValidateEmailAddresses | email(...)e.com [21] |  8.810 ns | 0.1919 ns | 0.4523 ns |  8.683 ns |         - |
| ValidateEmailAddresses | email@example.co.jp  |  7.811 ns | 0.1687 ns | 0.1657 ns |  7.854 ns |         - |
| ValidateEmailAddresses | email@example.com    |  5.705 ns | 0.0445 ns | 0.0372 ns |  5.712 ns |         - |
| ValidateEmailAddresses | email(...)e.com [25] |  8.807 ns | 0.1913 ns | 0.4547 ns |  8.749 ns |         - |
| ValidateEmailAddresses | email(...)e.com [27] |  7.978 ns | 0.0184 ns | 0.0154 ns |  7.985 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] |  7.967 ns | 0.0624 ns | 0.0487 ns |  7.967 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] | 10.079 ns | 0.0269 ns | 0.0239 ns | 10.079 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] |  8.500 ns | 0.0458 ns | 0.0428 ns |  8.502 ns |         - |
| ValidateEmailAddresses | Joe S(...).com&gt; [29] |  8.938 ns | 0.0752 ns | 0.0666 ns |  8.941 ns |         - |
| ValidateEmailAddresses | plainaddress         |  3.711 ns | 0.0102 ns | 0.0096 ns |  3.712 ns |         - |
