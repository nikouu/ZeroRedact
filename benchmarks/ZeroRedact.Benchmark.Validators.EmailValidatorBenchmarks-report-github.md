```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 265KF 3.90GHz, 1 CPU, 20 logical and 20 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3


```
| Method                 | emailAddress         | Mean     | Error     | StdDev    | Median   | Allocated |
|----------------------- |--------------------- |---------:|----------:|----------:|---------:|----------:|
| ValidateEmailAddresses | _______@example.com  | 5.990 ns | 0.1348 ns | 0.2018 ns | 5.866 ns |         - |
| ValidateEmailAddresses | .email@example.com   | 6.146 ns | 0.1382 ns | 0.3712 ns | 6.153 ns |         - |
| ValidateEmailAddresses | @example.com         | 3.925 ns | 0.0675 ns | 0.0527 ns | 3.922 ns |         - |
| ValidateEmailAddresses | #@%^%#$@#$@#.com     | 6.752 ns | 0.1472 ns | 0.2459 ns | 6.753 ns |         - |
| ValidateEmailAddresses | email(...)e.com [24] | 2.803 ns | 0.0701 ns | 0.1719 ns | 2.798 ns |         - |
| ValidateEmailAddresses | email.@example.com   | 7.384 ns | 0.1585 ns | 0.2514 ns | 7.218 ns |         - |
| ValidateEmailAddresses | email@example        | 3.970 ns | 0.0143 ns | 0.0112 ns | 3.969 ns |         - |
| ValidateEmailAddresses | email(...)e.com [21] | 8.663 ns | 0.1844 ns | 0.2816 ns | 8.671 ns |         - |
| ValidateEmailAddresses | email@example.co.jp  | 7.867 ns | 0.1239 ns | 0.1098 ns | 7.910 ns |         - |
| ValidateEmailAddresses | email@example.com    | 5.824 ns | 0.1313 ns | 0.2299 ns | 5.689 ns |         - |
| ValidateEmailAddresses | email(...)e.com [25] | 9.475 ns | 0.3721 ns | 1.0972 ns | 9.205 ns |         - |
| ValidateEmailAddresses | email(...)e.com [27] | 8.245 ns | 0.1790 ns | 0.2787 ns | 8.057 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] | 8.005 ns | 0.0446 ns | 0.0496 ns | 8.012 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] | 9.821 ns | 0.2109 ns | 0.3220 ns | 9.616 ns |         - |
| ValidateEmailAddresses | first(...)e.com [30] | 8.195 ns | 0.1787 ns | 0.2985 ns | 8.034 ns |         - |
| ValidateEmailAddresses | Joe S(...).com&gt; [29] | 8.925 ns | 0.0766 ns | 0.0640 ns | 8.892 ns |         - |
| ValidateEmailAddresses | plainaddress         | 3.793 ns | 0.0904 ns | 0.1297 ns | 3.707 ns |         - |
